using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TareaAPI.Data;
using TareaAPI.Models;

namespace TareaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "SoloAdmin")] // Estrictamente solo Admin para auditoría
    public class RegistroActividadesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RegistroActividadesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/RegistroActividades (Solo AdminProyecto: ver el historial completo)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RegistroActividad>>> GetRegistroActividades()
        {
            return await _context.RegistroActividades.Include(ra => ra.Usuario).ToListAsync();
        }
        
        // GET: api/RegistroActividades/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RegistroActividad>> GetRegistroActividad(int id)
        {
            var registro = await _context.RegistroActividades.FindAsync(id);
            
            if (registro == null)
            {
                return NotFound(new { Mensaje = $"Error: No se encontró el registro con ID {id}." });
            }
            return registro;
        }

        // POST: api/RegistroActividades (Solo AdminProyecto: Añadir manualmente un registro)
        [HttpPost]
        public async Task<ActionResult<RegistroActividad>> PostRegistroActividad(RegistroActividad registro)
        {
             if (!ModelState.IsValid) return BadRequest(ModelState);
             
             // Validar que el UsuarioId exista
             if (!_context.Usuarios.Any(u => u.Id == registro.UsuarioId))
             {
                return BadRequest(new { Mensaje = "Error: El UsuarioId especificado no existe." });
             }
             
             _context.RegistroActividades.Add(registro);
             await _context.SaveChangesAsync();
             return CreatedAtAction("GetRegistroActividad", new { id = registro.Id }, new { Mensaje = "Registro de actividad creado satisfactoriamente." });
        }
        
        // PUT: api/RegistroActividades/5 (Solo AdminProyecto: Modificación)
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRegistroActividad(int id, RegistroActividad registro)
        {
            if (id != registro.Id) return BadRequest();
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existingRegistro = await _context.RegistroActividades.FindAsync(id);
            if (existingRegistro == null)
            {
                return NotFound(new { Mensaje = $"Error: El registro con ID {id} no se encontró para modificar." });
            }

            // Validar que el UsuarioId exista
             if (!_context.Usuarios.Any(u => u.Id == registro.UsuarioId))
             {
                return BadRequest(new { Mensaje = "Error: El UsuarioId especificado no existe." });
             }
            
            _context.Entry(existingRegistro).CurrentValues.SetValues(registro);
            _context.Entry(existingRegistro).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(new { Mensaje = "Registro de actividad actualizado satisfactoriamente." });
        }

        // DELETE: api/RegistroActividades/5 (Solo AdminProyecto: Eliminación)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRegistroActividad(int id)
        {
            var registro = await _context.RegistroActividades.FindAsync(id);
            if (registro == null)
            {
                return NotFound(new { Mensaje = $"Error: El registro con ID {id} no existe." });
            }

            _context.RegistroActividades.Remove(registro);
            await _context.SaveChangesAsync();

            return Ok(new { Mensaje = "Registro de actividad eliminado satisfactoriamente." });
        }
    }
}