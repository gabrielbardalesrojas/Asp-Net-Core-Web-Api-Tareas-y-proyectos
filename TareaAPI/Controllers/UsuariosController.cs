using BCrypt.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TareaAPI.Data;
using TareaAPI.Models;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;

namespace TareaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "SoloAdmin")] // Estrictamente solo AdminProyecto puede gestionar usuarios
    public class UsuariosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }

        // Modelo de DTO para la creación y actualización de usuarios
        public class UsuarioCreacionDto
        {
            [Required(ErrorMessage = "El nombre es obligatorio.")]
            [MaxLength(100)]
            public string Nombre { get; set; } = string.Empty;

            [Required(ErrorMessage = "El DNI es obligatorio.")]
            [RegularExpression(@"^\d{8}$", ErrorMessage = "El DNI debe tener exactamente 8 dígitos.")]
            public string Dni { get; set; } = string.Empty;

            [Required(ErrorMessage = "La contraseña es obligatoria.")]
            [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 dígitos.")]
            public string Password { get; set; } = string.Empty;

            [MaxLength(20)]
            public string Rol { get; set; } = Usuario.Desarrollador;
            
            public int? EquipoId { get; set; }
        }

        // GET: api/Usuarios
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Usuario>>> GetUsuarios()
        {
            // Solo devolvemos la información segura y omitimos el PasswordHash
            return await _context.Usuarios
                .Include(u => u.Equipo)
                .Select(u => new Usuario 
                { 
                    Id = u.Id, 
                    Nombre = u.Nombre, 
                    Dni = u.Dni, 
                    Rol = u.Rol, 
                    EquipoId = u.EquipoId,
                    Equipo = u.Equipo
                })
                .ToListAsync();
        }

        // Controllers/UsuariosController.cs (Fragmento a añadir o verificar)

        // GET: api/Usuarios/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Usuario>> GetUsuario(int id)
        {
            // Asegúrate de incluir las propiedades de navegación necesarias, como Equipo.
            var usuario = await _context.Usuarios
                .Include(u => u.Equipo)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (usuario == null)
            {
                return NotFound();
            }

            // Nota: Si usas DTOs, mapea el Usuario a un UsuarioDTO antes de devolverlo.
            // Si usas el modelo de EF directamente, recuerda la configuración de NewtonsoftJson 
            // en Program.cs para evitar bucles de referencia.
            return usuario;
        }
        // POST: api/Usuarios (Crear un nuevo usuario - Desarrollador por defecto)
        [HttpPost]
        public async Task<ActionResult<Usuario>> PostUsuario(UsuarioCreacionDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            // Verificación de existencia de DNI o Nombre
            if (await _context.Usuarios.AnyAsync(u => u.Dni == dto.Dni || u.Nombre == dto.Nombre))
            {
                return BadRequest(new { Mensaje = "Error: Ya existe un usuario con ese DNI o nombre." });
            }

            var nuevoUsuario = new Usuario
            {
                Nombre = dto.Nombre,
                Dni = dto.Dni,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password), // Hashear la contraseña
                Rol = dto.Rol,
                EquipoId = dto.EquipoId
            };

            _context.Usuarios.Add(nuevoUsuario);
            await _context.SaveChangesAsync();

            // Devolver DTO limpio (sin hash)
            return CreatedAtAction("GetUsuarios", new { id = nuevoUsuario.Id }, 
                new { 
                    Mensaje = "Usuario creado satisfactoriamente.", 
                    Usuario = new { nuevoUsuario.Id, nuevoUsuario.Nombre, nuevoUsuario.Rol, nuevoUsuario.Dni }
                });
        }

        // PUT: api/Usuarios/5 (Permite actualizar el Rol, DNI, o asignar equipo)
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUsuario(int id, UsuarioCreacionDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existingUser = await _context.Usuarios.FindAsync(id);
            if (existingUser == null)
            {
                return NotFound(new { Mensaje = $"Error: El usuario con ID {id} no existe para modificar." });
            }
            
            // El administrador no debe poder modificarse a sí mismo a menos que sea necesario
            if (existingUser.Id == int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!) && dto.Rol != existingUser.Rol)
            {
                // Si el administrador intenta cambiarse su propio rol, se requiere lógica avanzada o restricción.
                // Por ahora, lo permitimos, pero es una advertencia de seguridad.
            }
            
            // Actualización de propiedades (si la contraseña DTO no está vacía, la hasheamos)
            existingUser.Nombre = dto.Nombre;
            existingUser.Dni = dto.Dni;
            existingUser.Rol = dto.Rol;
            existingUser.EquipoId = dto.EquipoId;

            if (!string.IsNullOrEmpty(dto.Password))
            {
                existingUser.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password); 
            }

            _context.Entry(existingUser).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(new { Mensaje = $"Usuario {id} actualizado satisfactoriamente." });
        }

        // DELETE: api/Usuarios/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUsuario(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound(new { Mensaje = $"Error: El usuario con ID {id} no existe y no puede ser eliminado." });
            }
            
            // Seguridad: El administrador no puede eliminarse a sí mismo
            if (usuario.Id == int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!))
            {
                 return BadRequest(new { Mensaje = "Error: El administrador no puede eliminarse a sí mismo." });
            }

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();

            return Ok(new { Mensaje = $"Usuario {id} eliminado satisfactoriamente." });
        }
    }
}