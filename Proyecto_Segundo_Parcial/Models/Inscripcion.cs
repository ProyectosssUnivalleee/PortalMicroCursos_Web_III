using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Proyecto_Segundo_Parcial.Models
{
    public class Inscripcion
    {
        public int Id { get; set; }

        [Required]
        public string UsuarioId { get; set; } = string.Empty;

        public IdentityUser Usuario { get; set; } = null!;

        public int CursoId { get; set; }

        public Curso Curso { get; set; } = null!;

        public DateTime FechaInscripcion { get; set; }
            = DateTime.UtcNow;
    }
}
