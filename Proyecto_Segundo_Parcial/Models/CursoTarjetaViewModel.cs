using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto_Segundo_Parcial.Models
{
    public class CursoTarjetaViewModel
    {
        public int Id { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        public string Nivel { get; set; } = string.Empty;

        public int DuracionMinutos { get; set; }

        public int TotalLecciones { get; set; }

        // Texto corto para mostrar en las tarjetas del catálogo.
        public string Resumen =>
            Descripcion.Length <= 140
                ? Descripcion
                : Descripcion.Substring(0, 140).TrimEnd() + "…";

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
