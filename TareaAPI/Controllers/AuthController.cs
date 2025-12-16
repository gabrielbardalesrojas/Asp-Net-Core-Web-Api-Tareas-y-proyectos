using BCrypt.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TareaAPI.Data;
using TareaAPI.Models;
using TareaAPI.Services;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;

namespace TareaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IJwtService _jwtService;

        public AuthController(AppDbContext context, IJwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        // DTO para la solicitud de Login
        public class LoginModel
        {
            [Required]
            public string Nombre { get; set; } = string.Empty;

            [Required(ErrorMessage = "La contraseña es obligatoria.")]
            [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 dígitos.")] // Política de contraseña
            public string Password { get; set; } = string.Empty;
        }

        // DTO para la solicitud de Registro
        public class RegisterModel : LoginModel
        {
            [Required(ErrorMessage = "El DNI es obligatorio.")]
            [RegularExpression(@"^\d{8}$", ErrorMessage = "El DNI debe tener exactamente 8 dígitos.")]
            public string Dni { get; set; } = string.Empty;
        }

        // ----------------------------------------------------------------------
        // NUEVO ENDPOINT: REGISTRO
        // ----------------------------------------------------------------------
        [HttpPost("register")]
        [AllowAnonymous] // Permitir acceso sin autenticación
        public async Task<IActionResult> Register([FromBody] RegisterModel model)
        {
            if (!ModelState.IsValid)
            {
                // El manejo de errores de validación (DNI, Contraseña mínima) ya está configurado en Program.cs
                return BadRequest(ModelState); 
            }

            // 1. Verificar si ya existe un usuario con ese nombre o DNI
            if (await _context.Usuarios.AnyAsync(u => u.Nombre == model.Nombre || u.Dni == model.Dni))
            {
                return Conflict(new { Mensaje = "Error de registro: Ya existe un usuario con ese nombre o DNI." });
            }

            // 2. Crear y configurar el nuevo usuario
            var nuevoUsuario = new Usuario
            {
                Nombre = model.Nombre,
                Dni = model.Dni,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                Rol = Usuario.Desarrollador // <--- POLÍTICA APLICADA: Siempre Desarrollador
            };

            _context.Usuarios.Add(nuevoUsuario);
            await _context.SaveChangesAsync();

            // 3. Generar token para el inicio de sesión automático después del registro
            var token = _jwtService.GenerateToken(nuevoUsuario);

            return Ok(new 
            { 
                Mensaje = "Registro satisfactorio. Usuario asignado como Desarrollador.",
                Token = token,
                Rol = nuevoUsuario.Rol,
                UsuarioId = nuevoUsuario.Id
            });
        }

        // ----------------------------------------------------------------------
        // ENDPOINT EXISTENTE: LOGIN
        // ----------------------------------------------------------------------
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            if (!ModelState.IsValid)
            {
                return Unauthorized(ModelState); 
            }

            var usuario = await _context.Usuarios
                .SingleOrDefaultAsync(u => u.Nombre == model.Nombre);

            if (usuario == null || !BCrypt.Net.BCrypt.Verify(model.Password, usuario.PasswordHash))
            {
                return Unauthorized(new { Mensaje = "Nombre de usuario o contraseña incorrectos." });
            }

            var token = _jwtService.GenerateToken(usuario);

            return Ok(new 
            { 
                Mensaje = "Ingreso satisfactorio.",
                Token = token,
                Rol = usuario.Rol,
                UsuarioId = usuario.Id
            });
        }
    }
}