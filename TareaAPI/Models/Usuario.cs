using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TareaAPI.Models
{
    public class Usuario
    {
        
        public const string AdminProyecto = "AdminProyecto";
        public const string Desarrollador = "Desarrollador";
        
        
        public const string TareaPendiente = "Pendiente";
        public const string TareaEnCurso = "En Curso";
        public const string TareaFinalizada = "Finalizada";


        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El DNI es obligatorio.")]
        [RegularExpression(@"^\d{8}$", ErrorMessage = "El DNI debe tener exactamente 8 dígitos.")]
        public string Dni { get; set; } = string.Empty;

        
        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        public string PasswordHash { get; set; } = string.Empty;

        [Required(ErrorMessage = "El Rol es obligatorio.")]
        [MaxLength(20)]
        public string Rol { get; set; } = Desarrollador; // Valor por defecto
        
        public ICollection<Tarea>? TareasAsignadas { get; set; }

        public ICollection<Comentario>? Comentarios { get; set; } // Nuevo
        public ICollection<Notificacion>? Notificaciones { get; set; } // Nuevo
        public ICollection<RegistroActividad>? Registros { get; set; } // Nuevo

        // Nuevo: Relación de pertenencia a un equipo (muchos a uno)
        public int? EquipoId { get; set; } 
        public Equipo? Equipo { get; set; }
    }
}