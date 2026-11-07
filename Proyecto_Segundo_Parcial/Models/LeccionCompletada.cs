using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Proyecto_Segundo_Parcial.Models
{
    public class LeccionCompletada
    {
        public int Id { get; set; }

        [Required]
        public string UsuarioId { get; set; } = string.Empty;

        public IdentityUser Usuario { get; set; } = null!;

        public int LeccionId { get; set; }

        public Leccion Leccion { get; set; } = null!;

        public DateTime FechaCompletada { get; set; }
            = DateTime.UtcNow;
    }
}
