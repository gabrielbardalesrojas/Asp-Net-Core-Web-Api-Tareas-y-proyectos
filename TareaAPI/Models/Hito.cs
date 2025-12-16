using System.ComponentModel.DataAnnotations;

namespace TareaAPI.Models
{
    public class Hito
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del hito es obligatorio.")]
        [MaxLength(200)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de vencimiento es obligatoria.")]
        public DateTime FechaVencimiento { get; set; }

        public bool Completado { get; set; } = false;

        // Relación con Proyecto
        public int ProyectoId { get; set; }
        public Proyecto? Proyecto { get; set; }
    }
}