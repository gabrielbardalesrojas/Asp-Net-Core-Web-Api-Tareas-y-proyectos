using Microsoft.EntityFrameworkCore;
using TareaAPI.Models;
using BCrypt.Net;

namespace TareaAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Entidades Base
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Proyecto> Proyectos { get; set; }
        public DbSet<Tarea> Tareas { get; set; }

        // Nuevas Entidades
        public DbSet<Comentario> Comentarios { get; set; }
        public DbSet<Notificacion> Notificaciones { get; set; }
        public DbSet<Etiqueta> Etiquetas { get; set; }
        public DbSet<Prioridad> Prioridades { get; set; }
        public DbSet<RegistroActividad> RegistroActividades { get; set; }
        public DbSet<Equipo> Equipos { get; set; }
        public DbSet<Hito> Hitos { get; set; }
        
        // Tabla de Unión para la relación Muchos a Muchos entre Tarea y Etiqueta
        public DbSet<TareaEtiqueta> TareaEtiquetas { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // --- RELACIONES CLAVE ---

            // TAREA 
            modelBuilder.Entity<Tarea>()
                .HasOne(t => t.Proyecto)
                .WithMany(p => p.Tareas)
                .HasForeignKey(t => t.ProyectoId);

            modelBuilder.Entity<Tarea>()
                .HasOne(t => t.Asignado)
                .WithMany(u => u.TareasAsignadas)
                .HasForeignKey(t => t.AsignadoId);
                
            modelBuilder.Entity<Tarea>()
                .HasOne(t => t.Prioridad)
                .WithMany()
                .HasForeignKey(t => t.PrioridadId);

            // RELACIÓN MUCHOS A MUCHOS: Tarea <-> Etiqueta (usando tabla de unión)
            modelBuilder.Entity<TareaEtiqueta>().HasKey(te => new { te.TareaId, te.EtiquetaId });

            modelBuilder.Entity<TareaEtiqueta>()
                .HasOne(te => te.Tarea)
                .WithMany(t => t.TareaEtiquetas)
                .HasForeignKey(te => te.TareaId);

            modelBuilder.Entity<TareaEtiqueta>()
                .HasOne(te => te.Etiqueta)
                .WithMany(e => e.TareaEtiquetas)
                .HasForeignKey(te => te.EtiquetaId);

            // COMENTARIO
            modelBuilder.Entity<Comentario>()
                .HasOne(c => c.Tarea)
                .WithMany(t => t.Comentarios)
                .HasForeignKey(c => c.TareaId);

            modelBuilder.Entity<Comentario>()
                .HasOne(c => c.Usuario)
                .WithMany(u => u.Comentarios)
                .HasForeignKey(c => c.UsuarioId);

            // NOTIFICACION
            modelBuilder.Entity<Notificacion>()
                .HasOne(n => n.Usuario)
                .WithMany(u => u.Notificaciones)
                .HasForeignKey(n => n.UsuarioId);

            // REGISTRO ACTIVIDAD
            modelBuilder.Entity<RegistroActividad>()
                .HasOne(ra => ra.Usuario)
                .WithMany(u => u.Registros)
                .HasForeignKey(ra => ra.UsuarioId);

            // EQUIPO y USUARIO/PROYECTO
            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Equipo)
                .WithMany(e => e.Miembros)
                .HasForeignKey(u => u.EquipoId);

            modelBuilder.Entity<Proyecto>()
                .HasOne(p => p.Equipo)
                .WithMany(e => e.ProyectosAsignados)
                .HasForeignKey(p => p.EquipoId);
            
            // HITO
            modelBuilder.Entity<Hito>()
                .HasOne(h => h.Proyecto)
                .WithMany(p => p.Hitos)
                .HasForeignKey(h => h.ProyectoId);

            /*

            // SEED de Administrador (mantenido)
            modelBuilder.Entity<Usuario>().HasData(
                new Usuario { 
                    Id = 1, 
                    Nombre = "Admin Global",
                    Dni = "12345678",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    Rol = Usuario.AdminProyecto 
                }
            );
            */

            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                // Verifica si la entidad ya tiene un nombre de tabla establecido
                var tableName = entity.GetTableName();
                
                // Solo modificamos si tiene un nombre (para evitar problemas con vistas y joins internos)
                if (tableName != null) 
                {
                    entity.SetTableName(tableName.ToLowerInvariant());
                }
            }
        }
    }
    
    // Clase de Unión (Necesaria ya que Tarea tiene ICollection<Etiqueta>)
    // Nota: Esta clase debe estar en Models/ o definida aquí
    public class TareaEtiqueta
    {
        public int TareaId { get; set; }
        public Tarea? Tarea { get; set; }
        
        public int EtiquetaId { get; set; }
        public Etiqueta? Etiqueta { get; set; }
    }
}