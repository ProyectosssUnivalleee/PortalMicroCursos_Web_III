using System.ComponentModel.DataAnnotations;

namespace Proyecto_Segundo_Parcial.Models
{
    public class LeccionFormularioViewModel
    {
        public int Id { get; set; }

        public int CursoId { get; set; }

        [Required(ErrorMessage = "El título es obligatorio.")]
        [StringLength(150)]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El contenido es obligatorio.")]
        public string Contenido { get; set; } = string.Empty;
    }
}