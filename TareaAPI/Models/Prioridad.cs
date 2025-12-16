using System.ComponentModel.DataAnnotations;

namespace TareaAPI.Models
{
    public class Prioridad
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nivel de prioridad es obligatorio.")]
        [MaxLength(50)]
        public string Nivel { get; set; } = string.Empty;

        [Range(1, 10, ErrorMessage = "El valor debe estar entre 1 (más bajo) y 10 (más alto).")]
        public int Valor { get; set; } // Valor numérico para fácil ordenación
    }
}