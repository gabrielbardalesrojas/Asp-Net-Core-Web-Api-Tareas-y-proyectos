using System.ComponentModel.DataAnnotations;
using TareaAPI.Data; 
using TareaAPI.Models; 

namespace TareaAPI.Models
{
    public class Tarea
    {
        [Key]
        public int Id { get; set; }

        public int ProyectoId { get; set; }
        public Proyecto? Proyecto { get; set; }

        [Required(ErrorMessage = "El título de la tarea es obligatorio.")]
        [MaxLength(200)]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El estado de la tarea es obligatorio.")]
        [MaxLength(20)]
        public string Estado { get; set; } = Usuario.TareaPendiente;

        public int AsignadoId { get; set; }
        public Usuario? Asignado { get; set; }

        public int PrioridadId { get; set; }
        public Prioridad? Prioridad { get; set; } 

        public ICollection<Comentario>? Comentarios { get; set; }

        public ICollection<TareaEtiqueta>? TareaEtiquetas { get; set; } // ¡Esta es la correcta para EF Core!
    }
}