using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TareaAPI.Data;
using TareaAPI.Models;

namespace TareaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class HitosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public HitosController(AppDbContext context)
        {
            _context = context;
        }
        
        // GET: api/Hitos (DesarrolladorAcceso: Lectura)
        [HttpGet]
        [Authorize(Policy = "DesarrolladorAcceso")]
        public async Task<ActionResult<IEnumerable<Hito>>> GetHitos()
        {
            return await _context.Hitos.Include(h => h.Proyecto).ToListAsync();
        }
        
        // GET: api/Hitos/5
        [HttpGet("{id}")]
        [Authorize(Policy = "DesarrolladorAcceso")]
        public async Task<ActionResult<Hito>> GetHito(int id)
        {
            var hito = await _context.Hitos.Include(h => h.Proyecto).FirstOrDefaultAsync(h => h.Id == id);
            if (hito == null) return NotFound(new { Mensaje = $"Error: No se encontró el hito con ID {id}." });
            return hito;
        }

        // POST: api/Hitos (Solo AdminProyecto: Creación)
        [HttpPost]
        [Authorize(Policy = "SoloAdmin")]
        public async Task<ActionResult<Hito>> PostHito(Hito hito)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            
            if (!_context.Proyectos.Any(p => p.Id == hito.ProyectoId))
            {
                return BadRequest(new { Mensaje = "Error: El ProyectoId especificado no existe." });
            }

            _context.Hitos.Add(hito);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetHito", new { id = hito.Id }, new { Mensaje = "Hito creado satisfactoriamente." });
        }

        // PUT: api/Hitos/5 (Solo AdminProyecto: Modificación)
        [HttpPut("{id}")]
        [Authorize(Policy = "SoloAdmin")]
        public async Task<IActionResult> PutHito(int id, Hito hito)
        {
            if (id != hito.Id) return BadRequest();
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existingHito = await _context.Hitos.FindAsync(id);
            if (existingHito == null)
            {
                return NotFound(new { Mensaje = $"Error: El hito con ID {id} no se encontró para modificar." });
            }
            
            // Revisa que la FK siga siendo válida si se intenta cambiar
            if (!_context.Proyectos.Any(p => p.Id == hito.ProyectoId))
            {
                return BadRequest(new { Mensaje = "Error: El ProyectoId especificado no existe." });
            }

            _context.Entry(existingHito).CurrentValues.SetValues(hito);
            _context.Entry(existingHito).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(new { Mensaje = "Hito actualizado satisfactoriamente." });
        }

        // DELETE: api/Hitos/5 (Solo AdminProyecto: Eliminación)
        [HttpDelete("{id}")]
        [Authorize(Policy = "SoloAdmin")]
        public async Task<IActionResult> DeleteHito(int id)
        {
            var hito = await _context.Hitos.FindAsync(id);
            if (hito == null)
            {
                return NotFound(new { Mensaje = $"Error: El hito con ID {id} no existe y no puede ser eliminado." });
            }

            _context.Hitos.Remove(hito);
            await _context.SaveChangesAsync();

            return Ok(new { Mensaje = "Hito eliminado satisfactoriamente." });
        }
    }
}