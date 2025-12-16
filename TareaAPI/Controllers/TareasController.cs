using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TareaAPI.Data;
using TareaAPI.Models;


namespace TareaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "DesarrolladorAcceso")] // Ambos roles pueden manipular tareas
    public class TareasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TareasController(AppDbContext context)
        {
            _context = context;
        }


        // GET: api/Tareas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Tarea>>> GetTareas()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdString == null || !int.TryParse(userIdString, out int userId))
            {
                return Unauthorized(new { Mensaje = "No se pudo identificar al usuario autenticado." });
            }

            IQueryable<Tarea> query = _context.Tareas
                .Include(t => t.Proyecto)
                .Include(t => t.Asignado)
                .Include(t => t.Prioridad)
                .Include(t => t.Comentarios!)
                .Include(t => t.TareaEtiquetas!)
                    .ThenInclude(te => te.Etiqueta!)
                .AsQueryable();

            if (!User.IsInRole("AdminProyecto"))
            {
                query = query.Where(t => t.AsignadoId == userId);
            }

            // ** CORRECCIÓN CLAVE: Quitamos .ThenBy(t => t.FechaCreacion)
            return await query
                .OrderByDescending(t => t.Prioridad.Valor)
                .ThenBy(t => t.Id) // Ordenar por ID para un orden consistente
                .ToListAsync();
        }
        // GET: api/Tareas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Tarea>> GetTarea(int id)
        {
             var tarea = await _context.Tareas
                .Include(t => t.Proyecto)
                .Include(t => t.Asignado)
                .Include(t => t.Prioridad)
.Include(t => t.Comentarios!) 
    .ThenInclude(c => c.Usuario!) 
.Include(t => t.TareaEtiquetas!) 
    .ThenInclude(te => te.Etiqueta!)
.FirstOrDefaultAsync(t => t.Id == id);
            
            if (tarea == null)
            {
                return NotFound(new { Mensaje = $"Error: No se encontró la tarea con el ID {id}." });
            }

            return tarea;
        }

        // POST: api/Tareas (AdminProyecto y Desarrollador pueden crear)
        [HttpPost]
        public async Task<ActionResult<Tarea>> PostTarea(Tarea tarea)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Validaciones de existencia de Claves Foráneas
            if (!await _context.Proyectos.AnyAsync(p => p.Id == tarea.ProyectoId))
            {
                return BadRequest(new { Mensaje = $"Error: El Proyecto con ID {tarea.ProyectoId} no existe." });
            }
            if (!await _context.Usuarios.AnyAsync(u => u.Id == tarea.AsignadoId))
            {
                 return BadRequest(new { Mensaje = $"Error: El Usuario asignado con ID {tarea.AsignadoId} no existe." });
            }
            if (!await _context.Prioridades.AnyAsync(p => p.Id == tarea.PrioridadId))
            {
                 return BadRequest(new { Mensaje = $"Error: La Prioridad con ID {tarea.PrioridadId} no existe." });
            }
            
            // Nota: La gestión de TareaEtiquetas debe hacerse después de guardar la tarea si se incluye un DTO.
            // Aquí solo guardamos la tarea base.

            _context.Tareas.Add(tarea);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetTarea", new { id = tarea.Id }, new { Mensaje = "Tarea creada satisfactoriamente." });
        }

        // PUT: api/Tareas/5 (AdminProyecto y Desarrollador pueden editar)
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTarea(int id, Tarea tarea)
        {
            if (id != tarea.Id) return BadRequest();
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existingTarea = await _context.Tareas.FindAsync(id);
            if (existingTarea == null)
            {
                return NotFound(new { Mensaje = $"Error: La tarea con ID {id} no se encontró para modificar." });
            }
            
            // Validaciones de existencia de Claves Foráneas
            if (!await _context.Proyectos.AnyAsync(p => p.Id == tarea.ProyectoId))
            {
                return BadRequest(new { Mensaje = $"Error: El Proyecto con ID {tarea.ProyectoId} no existe." });
            }
            if (!await _context.Usuarios.AnyAsync(u => u.Id == tarea.AsignadoId))
            {
                 return BadRequest(new { Mensaje = $"Error: El Usuario asignado con ID {tarea.AsignadoId} no existe." });
            }
            if (!await _context.Prioridades.AnyAsync(p => p.Id == tarea.PrioridadId))
            {
                 return BadRequest(new { Mensaje = $"Error: La Prioridad con ID {tarea.PrioridadId} no existe." });
            }
            
            // Actualización de propiedades
            _context.Entry(existingTarea).CurrentValues.SetValues(tarea);
            _context.Entry(existingTarea).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Tareas.Any(e => e.Id == id))
                {
                    return NotFound(new { Mensaje = $"Error: La tarea con ID {id} no existe." });
                }
                else
                {
                    throw;
                }
            }

            return Ok(new { Mensaje = "Tarea actualizada satisfactoriamente." });
        }

        // DELETE: api/Tareas/5 (Solo AdminProyecto: Eliminación)
        [HttpDelete("{id}")]
        [Authorize(Policy = "SoloAdmin")]
        public async Task<IActionResult> DeleteTarea(int id)
        {
            var tarea = await _context.Tareas.FindAsync(id);
            if (tarea == null)
            {
                return NotFound(new { Mensaje = $"Error: La tarea con ID {id} no existe y no puede ser eliminada." });
            }

            _context.Tareas.Remove(tarea);
            await _context.SaveChangesAsync();

            return Ok(new { Mensaje = "Tarea eliminada satisfactoriamente." });
        }
    }
}