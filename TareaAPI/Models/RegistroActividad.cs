using System.ComponentModel.DataAnnotations;

namespace TareaAPI.Models
{
    public class RegistroActividad
    {
        [Key]
        public int Id { get; set; }

        public DateTime FechaHora { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "El detalle de la acción es obligatorio.")]
        [MaxLength(500)]
        public string Accion { get; set; } = string.Empty; // Ejemplo: "Actualizó estado de Tarea #5 a Finalizada"

        // ID de la entidad afectada (Proyecto o Tarea)
        public int? EntidadId { get; set; }

        [MaxLength(50)]
        public string TipoEntidad { get; set; } = string.Empty; // Ejemplo: "Proyecto", "Tarea"

        // Relación con Usuario (quién realizó la acción)
        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }
    }
}