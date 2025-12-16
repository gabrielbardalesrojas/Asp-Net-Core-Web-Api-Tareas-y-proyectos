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
    [Authorize(Roles = "Desarrollador, AdminProyecto")]
    public class MiPanelController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MiPanelController(AppDbContext context)
        {
            _context = context;
        }

        // Método auxiliar para obtener el ID del usuario
        private int? GetUserId()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(userIdString, out int userId))
            {
                return userId;
            }
            return null;
        }

        // =================================================================
        // 1. TAREAS ASIGNADAS CON ETIQUETAS (GET /api/MiPanel/tareas)
        // =================================================================

        [HttpGet("tareas")]
        public async Task<ActionResult<IEnumerable<object>>> GetMisTareasAsignadas()
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var tareas = await _context.Tareas
                .Include(t => t.Proyecto!)
                    .ThenInclude(p => p.Equipo)
                .Include(t => t.Prioridad)
                .Include(t => t.Asignado)
                .Include(t => t.TareaEtiquetas!)
                    .ThenInclude(te => te.Etiqueta)
                .Where(t => t.AsignadoId == userId)
                .OrderByDescending(t => t.Prioridad.Valor)
                .Select(t => new
                {
                    t.Id,
                    t.Titulo,
                    t.Estado,
                    t.ProyectoId,
                    Proyecto = t.Proyecto != null ? new
                    {
                        t.Proyecto.Id,
                        t.Proyecto.Nombre,
                        t.Proyecto.Descripcion,
                        Equipo = t.Proyecto.Equipo != null ? new
                        {
                            t.Proyecto.Equipo.Id,
                            t.Proyecto.Equipo.Nombre
                        } : null
                    } : null,
                    Prioridad = t.Prioridad != null ? new
                    {
                        t.Prioridad.Id,
                        t.Prioridad.Nivel,
                        t.Prioridad.Valor
                    } : null,
                    Asignado = t.Asignado != null ? new
                    {
                        t.Asignado.Id,
                        t.Asignado.Nombre
                    } : null,
                    Etiquetas = t.TareaEtiquetas!.Select(te => new
                    {
                        te.Etiqueta!.Id,
                        te.Etiqueta.Nombre,
                        te.Etiqueta.ColorHex
                    }).ToList()
                })
                .ToListAsync();

            return Ok(tareas);
        }

        // =================================================================
        // 2. DETALLES DE UNA TAREA (GET /api/MiPanel/tareas/{id})
        // =================================================================

        [HttpGet("tareas/{id}")]
        public async Task<ActionResult<object>> GetTareaDetalle(int id)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var tarea = await _context.Tareas
                .Include(t => t.Proyecto!)
                    .ThenInclude(p => p.Equipo)
                .Include(t => t.Prioridad)
                .Include(t => t.Asignado)
                .Include(t => t.TareaEtiquetas!)
                    .ThenInclude(te => te.Etiqueta)
                .Where(t => t.Id == id && t.AsignadoId == userId)
                .Select(t => new
                {
                    t.Id,
                    t.Titulo,
                    t.Estado,
                    t.ProyectoId,
                    Proyecto = t.Proyecto != null ? new
                    {
                        t.Proyecto.Id,
                        t.Proyecto.Nombre,
                        t.Proyecto.Descripcion,
                        t.Proyecto.FechaInicio,
                        t.Proyecto.FechaFin,
                        Equipo = t.Proyecto.Equipo != null ? new
                        {
                            t.Proyecto.Equipo.Id,
                            t.Proyecto.Equipo.Nombre
                        } : null
                    } : null,
                    Prioridad = t.Prioridad != null ? new
                    {
                        t.Prioridad.Id,
                        t.Prioridad.Nivel,
                        t.Prioridad.Valor
                    } : null,
                    Asignado = t.Asignado != null ? new
                    {
                        t.Asignado.Id,
                        t.Asignado.Nombre
                    } : null,
                    Etiquetas = t.TareaEtiquetas!.Select(te => new
                    {
                        te.Etiqueta!.Id,
                        te.Etiqueta.Nombre,
                        te.Etiqueta.ColorHex
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (tarea == null)
                return NotFound(new { Mensaje = "Tarea no encontrada o no tienes permiso para verla." });

            return Ok(tarea);
        }

        // =================================================================
        // 3. COMENTARIOS DE UNA TAREA (GET /api/MiPanel/tareas/{id}/comentarios)
        // =================================================================

        [HttpGet("tareas/{id}/comentarios")]
        public async Task<ActionResult<IEnumerable<object>>> GetComentariosTarea(int id)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            // Verificar que la tarea existe y está asignada al usuario
            var tareaExiste = await _context.Tareas
                .AnyAsync(t => t.Id == id && t.AsignadoId == userId);

            if (!tareaExiste)
                return NotFound(new { Mensaje = "Tarea no encontrada o no tienes permiso para verla." });

            var comentarios = await _context.Comentarios
                .Include(c => c.Usuario)
                .Where(c => c.TareaId == id)
                .OrderByDescending(c => c.FechaCreacion)
                .Select(c => new
                {
                    c.Id,
                    c.Contenido,
                    c.FechaCreacion,
                    Usuario = new
                    {
                        c.Usuario!.Id,
                        c.Usuario.Nombre
                    }
                })
                .ToListAsync();

            return Ok(comentarios);
        }

        // =================================================================
        // 4. ACTUALIZAR ESTADO DE TAREA (PUT /api/MiPanel/tareas/estado/{id})
        // =================================================================

        public class TareaEstadoUpdateDTO
        {
            public string Estado { get; set; } = string.Empty;
        }

        [HttpPut("tareas/estado/{id}")]
        public async Task<IActionResult> UpdateTareaEstado(int id, TareaEstadoUpdateDTO dto)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var tarea = await _context.Tareas.FindAsync(id);

            if (tarea == null) return NotFound(new { Mensaje = "Tarea no encontrada." });

            if (tarea.AsignadoId != userId)
            {
                return StatusCode(403, new { Mensaje = "No tienes permiso para modificar el estado de esta tarea." });
            }

            tarea.Estado = dto.Estado;
            _context.Entry(tarea).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException) when (!_context.Tareas.Any(e => e.Id == id))
            {
                return NotFound();
            }

            return Ok(new { Mensaje = "Estado actualizado exitosamente." });
        }

        // =================================================================
        // 5. AÑADIR COMENTARIO A TAREA (POST /api/MiPanel/comentarios)
        // =================================================================

        public class ComentarioCreateDTO
        {
            [System.ComponentModel.DataAnnotations.Required]
            public int TareaId { get; set; }
            [System.ComponentModel.DataAnnotations.Required]
            public string Contenido { get; set; } = string.Empty;
        }

        [HttpPost("comentarios")]
        public async Task<ActionResult> PostComentario(ComentarioCreateDTO dto)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var tareaExistente = await _context.Tareas.FindAsync(dto.TareaId);
            if (tareaExistente == null) return NotFound(new { Mensaje = "Tarea no encontrada." });

            var nuevoComentario = new Comentario
            {
                TareaId = dto.TareaId,
                UsuarioId = userId.Value,
                Contenido = dto.Contenido,
                FechaCreacion = DateTime.Now
            };

            _context.Comentarios.Add(nuevoComentario);
            await _context.SaveChangesAsync();

            return Ok(new { Mensaje = "Comentario añadido exitosamente." });
        }

        // =================================================================
        // 6. VER NOTIFICACIONES (GET /api/MiPanel/notificaciones)
        // =================================================================

        [HttpGet("notificaciones")]
        public async Task<ActionResult<IEnumerable<Notificacion>>> GetMisNotificaciones()
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var notificaciones = await _context.Notificaciones
                .Where(n => n.UsuarioId == userId)
                .OrderByDescending(n => n.FechaCreacion)
                .ToListAsync();

            return notificaciones;
        }

        // =================================================================
        // 7. MARCAR NOTIFICACIÓN COMO LEÍDA (PUT /api/MiPanel/notificaciones/{id}/marcar-leida)
        // =================================================================

        [HttpPut("notificaciones/{id}/marcar-leida")]
        public async Task<IActionResult> MarcarNotificacionLeida(int id)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var notificacion = await _context.Notificaciones.FindAsync(id);

            if (notificacion == null)
                return NotFound(new { Mensaje = "Notificación no encontrada." });

            if (notificacion.UsuarioId != userId)
            {
                return StatusCode(403, new { Mensaje = "No tienes permiso para modificar esta notificación." });
            }

            notificacion.Leida = true;
            _context.Entry(notificacion).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException) when (!_context.Notificaciones.Any(e => e.Id == id))
            {
                return NotFound();
            }

            return Ok(new { Mensaje = "Notificación marcada como leída." });
        }

        // =================================================================
        // 8. MARCAR TODAS LAS NOTIFICACIONES COMO LEÍDAS (PUT /api/MiPanel/notificaciones/marcar-todas-leidas)
        // =================================================================

        [HttpPut("notificaciones/marcar-todas-leidas")]
        public async Task<IActionResult> MarcarTodasNotificacionesLeidas()
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var notificacionesNoLeidas = await _context.Notificaciones
                .Where(n => n.UsuarioId == userId && !n.Leida)
                .ToListAsync();

            if (notificacionesNoLeidas.Count == 0)
            {
                return Ok(new { Mensaje = "No hay notificaciones pendientes." });
            }

            foreach (var notificacion in notificacionesNoLeidas)
            {
                notificacion.Leida = true;
            }

            await _context.SaveChangesAsync();

            return Ok(new { Mensaje = $"{notificacionesNoLeidas.Count} notificaciones marcadas como leídas." });
        }

        // =================================================================
        // 9. OBTENER PROYECTOS CON HITOS Y MIEMBROS (GET /api/MiPanel/proyectos)
        // =================================================================

        [HttpGet("proyectos")]
        public async Task<ActionResult<IEnumerable<object>>> GetMisProyectos()
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            // Obtener proyectos únicos donde el usuario tiene tareas asignadas
            var proyectosIds = await _context.Tareas
                .Where(t => t.AsignadoId == userId)
                .Select(t => t.ProyectoId)
                .Distinct()
                .ToListAsync();

            var proyectos = await _context.Proyectos
                .Include(p => p.Equipo!)
                    .ThenInclude(e => e.Miembros)
                .Include(p => p.Hitos)
                .Where(p => proyectosIds.Contains(p.Id))
                .Select(p => new
                {
                    p.Id,
                    p.Nombre,
                    p.Descripcion,
                    p.FechaInicio,
                    p.FechaFin,
                    Equipo = p.Equipo != null ? new
                    {
                        p.Equipo.Id,
                        p.Equipo.Nombre,
                        Miembros = p.Equipo.Miembros!.Select(m => new
                        {
                            m.Id,
                            m.Nombre,
                            m.Rol
                        }).ToList()
                    } : null,
                    Hitos = p.Hitos!.Select(h => new
                    {
                        h.Id,
                        h.Nombre,
                        // h.Descripcion,  // <--- ELIMINAR O COMENTAR: NO EXISTE EN LA DB
                        h.FechaVencimiento, // <--- CORRECCIÓN: Usar FechaVencimiento
                        h.Completado
                    }).OrderBy(h => h.FechaVencimiento).ToList(),
                    Estadisticas = new
                    {
                        TotalTareas = _context.Tareas.Count(t => t.ProyectoId == p.Id && t.AsignadoId == userId),
                        TareasPendientes = _context.Tareas.Count(t => t.ProyectoId == p.Id && t.AsignadoId == userId && t.Estado == "Pendiente"),
                        TareasEnCurso = _context.Tareas.Count(t => t.ProyectoId == p.Id && t.AsignadoId == userId && t.Estado == "En Curso"),
                        TareasFinalizadas = _context.Tareas.Count(t => t.ProyectoId == p.Id && t.AsignadoId == userId && t.Estado == "Finalizada")
                    }
                })
                .OrderBy(p => p.FechaInicio)
                .ToListAsync();

            return Ok(proyectos);
        }

        // =================================================================
        // 10. OBTENER REGISTRO DE ACTIVIDADES (GET /api/MiPanel/actividades)
        // =================================================================

        // MiPanelController.cs - Sección 10. OBTENER REGISTRO DE ACTIVIDADES (Línea ~418)

        [HttpGet("actividades")]
        public async Task<ActionResult<IEnumerable<object>>> GetMisActividades()
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var actividades = await _context.RegistroActividades
                .Include(r => r.Usuario)
                // .Include(r => r.Tarea) // <--- ERROR DE COMPILACIÓN: ELIMINAR/COMENTAR
                .Where(r => r.UsuarioId == userId)
                .OrderByDescending(r => r.FechaHora) // <--- CORRECCIÓN: Usar la propiedad real 'FechaHora'
                .Select(r => new
                {
                    r.Id,
                    r.Accion,
                    FechaAccion = r.FechaHora, // <--- CORRECCIÓN: Usar 'FechaHora' y mapearlo a 'FechaAccion' para el cliente
                    Usuario = new
                    {
                        r.Usuario!.Id,
                        r.Usuario.Nombre
                    },
                    // Usamos las propiedades genéricas del modelo para identificar la tarea o proyecto
                    EntidadId = r.EntidadId,
                    TipoEntidad = r.TipoEntidad
                    // ELIMINAR/COMENTAR EL BLOQUE Tarea = r.Tarea != null...
                })
                .ToListAsync();

            return Ok(actividades);
        }
    }
}