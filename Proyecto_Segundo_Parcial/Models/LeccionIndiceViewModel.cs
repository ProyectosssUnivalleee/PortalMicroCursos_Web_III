using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto_Segundo_Parcial.Models
{
    public class LeccionIndiceViewModel
    {
        public int Id { get; set; }

        public string Titulo { get; set; } = string.Empty;
        public bool Completada { get; set; }
    }
}
