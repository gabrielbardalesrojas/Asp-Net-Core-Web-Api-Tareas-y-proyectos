using System.ComponentModel.DataAnnotations;

namespace TareaAPI.Models
{
    public class Proyecto : IValidatableObject
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del proyecto debe ir.")]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [MaxLength(100, ErrorMessage = "La descripción no puede exceder los 100 caracteres.")]
        public string Descripcion { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de inicio es obligatoria.")]
        public DateTime FechaInicio { get; set; }

        [Required(ErrorMessage = "La fecha de fin es obligatoria.")]
        public DateTime FechaFin { get; set; }
        
        public ICollection<Tarea>? Tareas { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (FechaInicio.Date < DateTime.Today)
            {
                yield return new ValidationResult("La Fecha de Inicio debe ser igual o mayor a la fecha actual.", new[] { nameof(FechaInicio) });
            }
            if (FechaFin.Date < FechaInicio.Date)
            {
                yield return new ValidationResult("La Fecha de Fin debe ser igual o mayor a la Fecha de Inicio.", new[] { nameof(FechaFin) });
            }
        }

        public ICollection<Hito>? Hitos { get; set; } // Nuevo

        // Nuevo: Relación de asignación a un equipo (muchos a uno)
        public int? EquipoId { get; set; }
        public Equipo? Equipo { get; set; }

// ... (método Validate)
    }
}