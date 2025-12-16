using System.ComponentModel.DataAnnotations;
using TareaAPI.Data; 
namespace TareaAPI.Models
{
    public class Etiqueta
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la etiqueta es obligatorio.")]
        [MaxLength(50)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(7)]
        public string ColorHex { get; set; } = "#CCCCCC"; // Ejemplo: #FF0000 para rojo

         public ICollection<TareaEtiqueta>? TareaEtiquetas { get; set; }
    }
}
