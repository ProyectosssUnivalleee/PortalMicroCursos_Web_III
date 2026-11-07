using System.ComponentModel.DataAnnotations;

namespace Proyecto_Segundo_Parcial.Models
{
    public class Leccion
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio.")]
        [StringLength(150)]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El contenido es obligatorio.")]
        public string Contenido { get; set; } = string.Empty;

        [Range(1, int.MaxValue,
            ErrorMessage = "El orden debe ser mayor a cero.")]
        public int Orden { get; set; }

        public int CursoId { get; set; }

        public Curso Curso { get; set; } = null!;

        public ICollection<LeccionCompletada> LeccionesCompletadas
        { get; set; } = new List<LeccionCompletada>();
    }
}
