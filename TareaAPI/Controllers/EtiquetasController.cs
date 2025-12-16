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
    public class EtiquetasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EtiquetasController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Etiquetas (DesarrolladorAcceso: Lectura)
        [HttpGet]
        [Authorize(Policy = "DesarrolladorAcceso")]
        public async Task<ActionResult<IEnumerable<Etiqueta>>> GetEtiquetas()
        {
            return await _context.Etiquetas.ToListAsync();
        }
        
        // GET: api/Etiquetas/5
        [HttpGet("{id}")]
        [Authorize(Policy = "DesarrolladorAcceso")]
        public async Task<ActionResult<Etiqueta>> GetEtiqueta(int id)
        {
            var etiqueta = await _context.Etiquetas.FindAsync(id);
            if (etiqueta == null) return NotFound(new { Mensaje = $"Error: No se encontró la etiqueta con ID {id}." });
            return etiqueta;
        }

        // POST: api/Etiquetas (Solo AdminProyecto: Creación)
        [HttpPost]
        [Authorize(Policy = "SoloAdmin")]
        public async Task<ActionResult<Etiqueta>> PostEtiqueta(Etiqueta etiqueta)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _context.Etiquetas.Add(etiqueta);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetEtiqueta", new { id = etiqueta.Id }, new { Mensaje = "Etiqueta creada satisfactoriamente." });
        }

        // PUT: api/Etiquetas/5 (Solo AdminProyecto: Modificación)
        [HttpPut("{id}")]
        [Authorize(Policy = "SoloAdmin")]
        public async Task<IActionResult> PutEtiqueta(int id, Etiqueta etiqueta)
        {
            if (id != etiqueta.Id) return BadRequest();
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existingEtiqueta = await _context.Etiquetas.FindAsync(id);
            if (existingEtiqueta == null)
            {
                return NotFound(new { Mensaje = $"Error: La etiqueta con ID {id} no se encontró para modificar." });
            }
            
            _context.Entry(existingEtiqueta).CurrentValues.SetValues(etiqueta);
            _context.Entry(existingEtiqueta).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(new { Mensaje = "Etiqueta actualizada satisfactoriamente." });
        }

        // DELETE: api/Etiquetas/5 (Solo AdminProyecto: Eliminación)
        [HttpDelete("{id}")]
        [Authorize(Policy = "SoloAdmin")]
        public async Task<IActionResult> DeleteEtiqueta(int id)
        {
            var etiqueta = await _context.Etiquetas.FindAsync(id);
            if (etiqueta == null)
            {
                return NotFound(new { Mensaje = $"Error: La etiqueta con ID {id} no existe y no puede ser eliminada." });
            }

            _context.Etiquetas.Remove(etiqueta);
            await _context.SaveChangesAsync();

            return Ok(new { Mensaje = "Etiqueta eliminada satisfactoriamente." });
        }
    }
}