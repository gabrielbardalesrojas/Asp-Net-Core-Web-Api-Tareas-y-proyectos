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
    public class NotificacionesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public NotificacionesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Notificaciones (Filtrar por el usuario autenticado)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Notificacion>>> GetMisNotificaciones()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdString == null || !int.TryParse(userIdString, out int userId))
            {
                return Unauthorized(new { Mensaje = "No se pudo identificar al usuario autenticado." });
            }

            // Solo devuelve notificaciones para el usuario logueado
            return await _context.Notificaciones
                .Where(n => n.UsuarioId == userId)
                .OrderByDescending(n => n.FechaCreacion)
                .ToListAsync();
        }
        
        // GET: api/Notificaciones/5 (Solo el dueño o Admin)
        [HttpGet("{id}")]
        public async Task<ActionResult<Notificacion>> GetNotificacion(int id)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdString == null || !int.TryParse(userIdString, out int userId)) return Unauthorized();

            var notificacion = await _context.Notificaciones.FindAsync(id);

            if (notificacion == null) return NotFound(new { Mensaje = $"Error: Notificación {id} no encontrada." });

            if (notificacion.UsuarioId != userId && !User.IsInRole(Usuario.AdminProyecto))
            {
                return StatusCode(403, new { Mensaje = "Acceso denegado: No tienes permiso para ver esta notificación." });
            }
            return notificacion;
        }
        // Controllers/NotificacionesController.cs

        // =======================================================
        // NUEVA ACCIÓN: GET ALL para Administrador (Auditoría)
        // =======================================================

        // GET: api/Notificaciones/auditoria
        // Esta acción está diseñada para ser llamada SOLO por el Admin para ver TODAS las notificaciones.
        [HttpGet("auditoria")]
        [Authorize(Roles = Usuario.AdminProyecto)] // Requiere rol AdminProyecto
        public async Task<ActionResult<IEnumerable<Notificacion>>> GetTodasNotificaciones()
        {
            // Cargar todas las notificaciones, incluyendo el Usuario para el nombre
            return await _context.Notificaciones
                .Include(n => n.Usuario!) // Asegurarse de incluir la relación
                .OrderByDescending(n => n.FechaCreacion)
                .ToListAsync();
        }
        // POST: api/Notificaciones (Principalmente creado internamente, pero el Admin puede forzar)
        [HttpPost]
        [Authorize(Policy = "SoloAdmin")]
        public async Task<ActionResult<Notificacion>> PostNotificacion(Notificacion notificacion)
        {
             if (!ModelState.IsValid) return BadRequest(ModelState);
             
             if (!_context.Usuarios.Any(u => u.Id == notificacion.UsuarioId))
             {
                return BadRequest(new { Mensaje = "Error: El UsuarioId especificado no existe." });
             }
             
             _context.Notificaciones.Add(notificacion);
             await _context.SaveChangesAsync();
             return CreatedAtAction("GetNotificacion", new { id = notificacion.Id }, new { Mensaje = "Notificación creada satisfactoriamente." });
        }

        // PUT: api/Notificaciones/marcarLeida/5 (Marcar como leída, solo el dueño o Admin)
        [HttpPut("marcarLeida/{id}")]
        public async Task<IActionResult> MarcarComoLeida(int id)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdString == null || !int.TryParse(userIdString, out int userId)) return Unauthorized();

            var notificacion = await _context.Notificaciones.FindAsync(id);
            
            if (notificacion == null) return NotFound(new { Mensaje = $"Error: Notificación {id} no encontrada." });
            
            if (notificacion.UsuarioId != userId && !User.IsInRole(Usuario.AdminProyecto))
            {
                return StatusCode(403, new { Mensaje = "Acceso denegado: Solo el dueño o el Admin pueden modificar el estado." });
            }

            notificacion.Leida = true;
            _context.Entry(notificacion).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(new { Mensaje = "Notificación marcada como leída satisfactoriamente." });
        }

        // DELETE: api/Notificaciones/5 (Solo AdminProyecto puede eliminar)
        [HttpDelete("{id}")]
        [Authorize(Policy = "SoloAdmin")]
        public async Task<IActionResult> DeleteNotificacion(int id)
        {
            var notificacion = await _context.Notificaciones.FindAsync(id);
            if (notificacion == null)
            {
                return NotFound(new { Mensaje = $"Error: La notificación con ID {id} no existe." });
            }

            _context.Notificaciones.Remove(notificacion);
            await _context.SaveChangesAsync();

            return Ok(new { Mensaje = "Notificación eliminada satisfactoriamente." });
        }
    }
}