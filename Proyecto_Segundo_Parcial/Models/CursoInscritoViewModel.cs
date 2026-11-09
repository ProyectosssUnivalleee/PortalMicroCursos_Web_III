using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto_Segundo_Parcial.Models
{
    public class CursoInscritoViewModel
    {
        public int CursoId { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string Nivel { get; set; } = string.Empty;

        public int DuracionMinutos { get; set; }

        public int TotalLecciones { get; set; }

        public DateTime FechaInscripcion { get; set; }

        public int LeccionesCompletadas { get; set; }

        public int? ProximaLeccionId { get; set; }

        public int Porcentaje =>
            TotalLecciones == 0
                ? 0
                : (int)Math.Round(100.0 * LeccionesCompletadas / TotalLecciones);

        public bool Terminado =>
            TotalLecciones > 0 && LeccionesCompletadas >= TotalLecciones;

        public string DuracionTexto
        {
            get
            {
                int horas = DuracionMinutos / 60;
                int minutos = DuracionMinutos % 60;

                if (horas > 0 && minutos > 0) return $"{horas} h {minutos} min";
                if (horas > 0) return $"{horas} h";
                return $"{minutos} min";
            }
        }
    }
}
