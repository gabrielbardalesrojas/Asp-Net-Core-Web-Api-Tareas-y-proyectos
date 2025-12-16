using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TareaAPI.Models
{
    public class Comentario
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El contenido del comentario es obligatorio.")]
        [MaxLength(500, ErrorMessage = "El comentario no puede exceder los 500 caracteres.")]
        public string Contenido { get; set; } = string.Empty;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        // Relación con Tarea
        public int TareaId { get; set; }
        public Tarea? Tarea { get; set; }

        // Relación con Usuario (quién lo hizo)
        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }
    }
}