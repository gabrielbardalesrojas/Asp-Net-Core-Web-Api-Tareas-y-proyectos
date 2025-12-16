using System.ComponentModel.DataAnnotations;

namespace TareaAPI.Models
{
    public class Equipo
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del equipo es obligatorio.")]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        public ICollection<Usuario>? Miembros { get; set; }
        public ICollection<Proyecto>? ProyectosAsignados { get; set; }
    }
}