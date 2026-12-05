using System;
using System.Collections.Generic;
using System.Text;

namespace Lock_In.Core.DTO
{
  public class MovimientoMensualDto
    {
        public int Mes { get; set; }

        public string NombreMes { get; set; } = string.Empty;

        public int SolicitudesAprobadas { get; set; }

        public int SolicitudesRechazadas { get; set; }

        public int SolicitudesCanceladas { get; set; }

        public int Inspecciones { get; set; }

        public int Mantenimientos { get; set; }
    }
}
