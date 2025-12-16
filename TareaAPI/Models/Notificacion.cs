using System.ComponentModel.DataAnnotations;

namespace TareaAPI.Models
{
    public class Notificacion
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El mensaje es obligatorio.")]
        [MaxLength(255)]
        public string Mensaje { get; set; } = string.Empty;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public bool Leida { get; set; } = false;

        // Relación con Usuario (quién debe recibir la notificación)
        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }
    }
}