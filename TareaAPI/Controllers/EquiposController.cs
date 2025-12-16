using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TareaAPI.Data;
using TareaAPI.Models;
using System.Security.Claims;

namespace TareaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EquiposController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EquiposController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Equipos (DesarrolladorAcceso: Lectura)
        [HttpGet]
        [Authorize(Policy = "DesarrolladorAcceso")]
        public async Task<ActionResult<IEnumerable<Equipo>>> GetEquipos()
        {
            return await _context.Equipos.Include(e => e.Miembros).ToListAsync();
        }

        // GET: api/Equipos/5 (DesarrolladorAcceso: Lectura)
        [HttpGet("{id}")]
        [Authorize(Policy = "DesarrolladorAcceso")]
        public async Task<ActionResult<Equipo>> GetEquipo(int id)
        {
            var equipo = await _context.Equipos.Include(e => e.Miembros).FirstOrDefaultAsync(e => e.Id == id);
            
            if (equipo == null)
            {
                return NotFound(new { Mensaje = $"Error: No se encontró el equipo con ID {id}." });
            }
            return equipo;
        }

        // POST: api/Equipos (Solo AdminProyecto: Creación)
        [HttpPost]
        [Authorize(Policy = "SoloAdmin")]
        public async Task<ActionResult<Equipo>> PostEquipo(Equipo equipo)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _context.Equipos.Add(equipo);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetEquipo", new { id = equipo.Id }, new { Mensaje = "Equipo creado satisfactoriamente." });
        }

        // PUT: api/Equipos/5 (Solo AdminProyecto: Modificación)
        [HttpPut("{id}")]
        [Authorize(Policy = "SoloAdmin")]
        public async Task<IActionResult> PutEquipo(int id, Equipo equipo)
        {
            if (id != equipo.Id) return BadRequest();
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existingEquipo = await _context.Equipos.FindAsync(id);
            if (existingEquipo == null)
            {
                return NotFound(new { Mensaje = $"Error: El equipo con ID {id} no se encontró para modificar." });
            }

            // Actualiza solo los valores permitidos
            existingEquipo.Nombre = equipo.Nombre;
            
            _context.Entry(existingEquipo).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(new { Mensaje = "Equipo actualizado satisfactoriamente." });
        }

        // DELETE: api/Equipos/5 (Solo AdminProyecto: Eliminación)
        [HttpDelete("{id}")]
        [Authorize(Policy = "SoloAdmin")]
        public async Task<IActionResult> DeleteEquipo(int id)
        {
            var equipo = await _context.Equipos.FindAsync(id);
            if (equipo == null)
            {
                return NotFound(new { Mensaje = $"Error: El equipo con ID {id} no existe y no puede ser eliminado." });
            }

            _context.Equipos.Remove(equipo);
            await _context.SaveChangesAsync();

            return Ok(new { Mensaje = "Equipo eliminado satisfactoriamente." });
        }
    }
}