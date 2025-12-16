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
    [Authorize(Policy = "DesarrolladorAcceso")] // Lectura para ambos roles
    public class ProyectosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProyectosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Proyecto>>> GetProyectos()
        {
            // 1. Obtener ID del usuario autenticado
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdString == null || !int.TryParse(userIdString, out int userId))
            {
                return Unauthorized(new { Mensaje = "No se pudo identificar al usuario autenticado." });
            }

            // 2. Base de la consulta
            IQueryable<Proyecto> query = _context.Proyectos
                .Include(p => p.Equipo)
                .AsQueryable();

            // 3. LÓGICA DE FILTRADO POR ROL
            if (!User.IsInRole("AdminProyecto")) // Si NO es AdminProyecto (Desarrollador)
            {
                // Obtener el EquipoId al que pertenece el usuario logueado
                var usuario = await _context.Usuarios
                                            .AsNoTracking()
                                            .Select(u => new { u.Id, u.EquipoId })
                                            .FirstOrDefaultAsync(u => u.Id == userId);

                // Si el usuario no existe, o no tiene un EquipoId, devuelve lista vacía
                if (usuario?.EquipoId == null)
                {
                    return Ok(new List<Proyecto>());
                }

                // Filtrar proyectos: solo aquellos asignados al equipo del usuario
                query = query.Where(p => p.EquipoId == usuario.EquipoId);
            }

            // 4. Ejecutar la consulta
            return await query.OrderByDescending(p => p.FechaInicio).ToListAsync();
        }

        // GET: api/Proyectos/5 (Ver proyecto y sus tareas/hitos)
        [HttpGet("{id}")]
        public async Task<ActionResult<Proyecto>> GetProyecto(int id)
        {
            var proyecto = await _context.Proyectos
                .Include(p => p.Equipo)
                .Include(p => p.Tareas!)
                    .ThenInclude(t => t.Asignado) // Quién tiene la tarea
                .Include(p => p.Hitos!)
                .FirstOrDefaultAsync(p => p.Id == id);

           
            if (proyecto == null)
            {
                return NotFound(new { Mensaje = $"Error: No se encontró ningún proyecto con el ID {id}." });
            }

            return proyecto;
        }

        // POST: api/Proyectos (Solo AdminProyecto: Creación)
        [HttpPost]
        [Authorize(Policy = "SoloAdmin")]
        public async Task<ActionResult<Proyecto>> PostProyecto(Proyecto proyecto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Validación de existencia de EquipoId (si está presente)
            if (proyecto.EquipoId.HasValue && !await _context.Equipos.AnyAsync(e => e.Id == proyecto.EquipoId))
            {
                return BadRequest(new { Mensaje = $"Error: El Equipo con ID {proyecto.EquipoId} no existe." });
            }

            _context.Proyectos.Add(proyecto);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetProyecto", new { id = proyecto.Id }, new { Mensaje = "Proyecto creado satisfactoriamente." });
        }
        
        // PUT: api/Proyectos/5 (Solo AdminProyecto: Modificación)
        [HttpPut("{id}")]
        [Authorize(Policy = "SoloAdmin")]
        public async Task<IActionResult> PutProyecto(int id, Proyecto proyecto)
        {
            if (id != proyecto.Id) return BadRequest();
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existingProyecto = await _context.Proyectos.FindAsync(id);
            if (existingProyecto == null)
            {
                return NotFound(new { Mensaje = $"Error: El proyecto con ID {id} no se encontró para modificar." });
            }

            // Validación de existencia de EquipoId
            if (proyecto.EquipoId.HasValue && !await _context.Equipos.AnyAsync(e => e.Id == proyecto.EquipoId))
            {
                return BadRequest(new { Mensaje = $"Error: El Equipo con ID {proyecto.EquipoId} no existe." });
            }

            _context.Entry(existingProyecto).CurrentValues.SetValues(proyecto);
            _context.Entry(existingProyecto).State = EntityState.Modified;
            
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Proyectos.Any(e => e.Id == id))
                {
                    return NotFound(new { Mensaje = $"Error: El proyecto con ID {id} no existe." });
                }
                else
                {
                    throw;
                }
            }

            return Ok(new { Mensaje = "Proyecto actualizado satisfactoriamente." });
        }

        // DELETE: api/Proyectos/5 (Solo AdminProyecto: Eliminación)
        [HttpDelete("{id}")]
        [Authorize(Policy = "SoloAdmin")]
        public async Task<IActionResult> DeleteProyecto(int id)
        {
            var proyecto = await _context.Proyectos.FindAsync(id);
            if (proyecto == null)
            {
                return NotFound(new { Mensaje = $"Error: El proyecto con ID {id} no existe y no puede ser eliminado." });
            }

            _context.Proyectos.Remove(proyecto);
            await _context.SaveChangesAsync();

            return Ok(new { Mensaje = "Proyecto eliminado satisfactoriamente." });
        }
    }
}