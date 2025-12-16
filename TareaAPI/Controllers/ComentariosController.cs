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
    [Authorize(Policy = "DesarrolladorAcceso")]
    public class ComentariosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ComentariosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Comentarios?tareaId=5 (Ambos roles: ver comentarios)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Comentario>>> GetComentarios([FromQuery] int? tareaId)
        {
            var query = _context.Comentarios.AsQueryable();

            if (tareaId.HasValue)
            {
                query = query.Where(c => c.TareaId == tareaId.Value);
            }

            return await query.Include(c => c.Usuario).ToListAsync();
        }

        // POST: api/Comentarios (Ambos roles: crear comentario, forzando la autoría)
        [HttpPost]
        public async Task<ActionResult<Comentario>> PostComentario(Comentario comentario)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdString == null || !int.TryParse(userIdString, out int userId))
            {
                 return Unauthorized(new { Mensaje = "Usuario no identificado." });
            }

            // Forzar que el UsuarioId sea el del usuario autenticado
            comentario.UsuarioId = userId; 

            // Validar que el Proyecto y la Tarea existen
            if (!_context.Tareas.Any(t => t.Id == comentario.TareaId))
            {
                return BadRequest(new { Mensaje = "Error: La TareaId especificada no existe." });
            }

            _context.Comentarios.Add(comentario);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetComentarios", new { id = comentario.Id }, new { Mensaje = "Comentario añadido satisfactoriamente." });
        }

        // PUT: api/Comentarios/5 (Permitido a Admin, o al autor del comentario)
        [HttpPut("{id}")]
        public async Task<IActionResult> PutComentario(int id, Comentario comentario)
        {
            if (id != comentario.Id) return BadRequest();
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existingComentario = await _context.Comentarios.FindAsync(id);
            if (existingComentario == null)
            {
                return NotFound(new { Mensaje = $"Error: El comentario con ID {id} no se encontró para modificar." });
            }

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isAdmin = User.IsInRole(Usuario.AdminProyecto);

            // Restricción: Solo el autor o el Admin pueden modificar
            if (!isAdmin && existingComentario.UsuarioId != int.Parse(userIdString!))
            {
                return StatusCode(403, new { Mensaje = "Acceso denegado: Solo el autor o el AdminProyecto pueden modificar este comentario." });
            }

            // Actualizar contenido (la fecha de creación no se toca)
            existingComentario.Contenido = comentario.Contenido;
            
            _context.Entry(existingComentario).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(new { Mensaje = "Comentario actualizado satisfactoriamente." });
        }

        // DELETE: api/Comentarios/5 (Solo Admin Proyecto puede eliminar cualquiera)
        [HttpDelete("{id}")]
        [Authorize(Policy = "SoloAdmin")] // Solo Admin puede borrar cualquier comentario
        public async Task<IActionResult> DeleteComentario(int id)
        {
            var comentario = await _context.Comentarios.FindAsync(id);
            if (comentario == null)
            {
                return NotFound(new { Mensaje = $"Error: El comentario con ID {id} no existe." });
            }

            _context.Comentarios.Remove(comentario);
            await _context.SaveChangesAsync();

            return Ok(new { Mensaje = "Comentario eliminado satisfactoriamente." });
        }
    }
}