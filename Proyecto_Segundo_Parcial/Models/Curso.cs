using System.ComponentModel.DataAnnotations;

namespace Proyecto_Segundo_Parcial.Models
{
    public class Curso
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio.")]
        [StringLength(150)]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [StringLength(3000)]
        public string Descripcion { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nivel es obligatorio.")]
        [StringLength(30)]
        public string Nivel { get; set; } = string.Empty;

        [Display(Name = "Duración en minutos")]
        [Range(1, 100000, ErrorMessage = "La duración debe ser mayor a cero.")]
        public int DuracionMinutos { get; set; }

        public bool Publicado { get; set; } = false;

        public ICollection<Leccion> Lecciones { get; set; }
            = new List<Leccion>();

        public ICollection<Inscripcion> Inscripciones { get; set; }
            = new List<Inscripcion>();

    }
}
