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
    public class PrioridadesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PrioridadesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Prioridades (DesarrolladorAcceso: Lectura)
        [HttpGet]
        [Authorize(Policy = "DesarrolladorAcceso")]
        public async Task<ActionResult<IEnumerable<Prioridad>>> GetPrioridades()
        {
            return await _context.Prioridades.OrderByDescending(p => p.Valor).ToListAsync();
        }

        // GET: api/Prioridades/5
        [HttpGet("{id}")]
        [Authorize(Policy = "DesarrolladorAcceso")]
        public async Task<ActionResult<Prioridad>> GetPrioridad(int id)
        {
            var prioridad = await _context.Prioridades.FindAsync(id);
            if (prioridad == null) return NotFound(new { Mensaje = $"Error: No se encontró la prioridad con ID {id}." });
            return prioridad;
        }

        // POST: api/Prioridades (Solo AdminProyecto: Creación)
        [HttpPost]
        [Authorize(Policy = "SoloAdmin")]
        public async Task<ActionResult<Prioridad>> PostPrioridad(Prioridad prioridad)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _context.Prioridades.Add(prioridad);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPrioridad", new { id = prioridad.Id }, new { Mensaje = "Prioridad creada satisfactoriamente." });
        }

        // PUT: api/Prioridades/5 (Solo AdminProyecto: Modificación)
        [HttpPut("{id}")]
        [Authorize(Policy = "SoloAdmin")]
        public async Task<IActionResult> PutPrioridad(int id, Prioridad prioridad)
        {
            if (id != prioridad.Id) return BadRequest();
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existingPrioridad = await _context.Prioridades.FindAsync(id);
            if (existingPrioridad == null)
            {
                return NotFound(new { Mensaje = $"Error: La prioridad con ID {id} no se encontró para modificar." });
            }
            
            _context.Entry(existingPrioridad).CurrentValues.SetValues(prioridad);
            _context.Entry(existingPrioridad).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(new { Mensaje = "Prioridad actualizada satisfactoriamente." });
        }

        // DELETE: api/Prioridades/5 (Solo AdminProyecto: Eliminación)
        [HttpDelete("{id}")]
        [Authorize(Policy = "SoloAdmin")]
        public async Task<IActionResult> DeletePrioridad(int id)
        {
            var prioridad = await _context.Prioridades.FindAsync(id);
            if (prioridad == null)
            {
                return NotFound(new { Mensaje = $"Error: La prioridad con ID {id} no existe y no puede ser eliminada." });
            }

            _context.Prioridades.Remove(prioridad);
            await _context.SaveChangesAsync();

            return Ok(new { Mensaje = "Prioridad eliminada satisfactoriamente." });
        }
    }
}