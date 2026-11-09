using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto_Segundo_Parcial.Models
{
    public class LeccionVistaViewModel
    {
        public int Id { get; set; }

        public int CursoId { get; set; }

        public string CursoTitulo { get; set; } = string.Empty;

        public string Titulo { get; set; } = string.Empty;

        public string Contenido { get; set; } = string.Empty;
        public List<LeccionIndiceViewModel> Indice { get; set; }
            = new List<LeccionIndiceViewModel>();
        public bool Completada { get; set; }
        public int Posicion { get; set; }

        public int Total => Indice.Count;

        public int? AnteriorId { get; set; }

        public int? SiguienteId { get; set; }
    }
}
