using System;
using System.Collections.Generic;
using System.Text;

namespace Lock_In.Core.DTO
{
    public class ResumenKpiLockInDto
    {
        public int SolicitudesAprobadas { get; set; }

        public int SolicitudesRechazadas { get; set; }

        public int SolicitudesCanceladas { get; set; }

        public int TotalInspecciones { get; set; }

        public int TotalMantenimientos { get; set; }

        public int CasillerosDisponibles { get; set; }

        public int CasillerosOcupados { get; set; }

        public int CasillerosInaccesibles { get; set; }

        public int LlavesDisponibles { get; set; }

        public int LlavesPerdidas { get; set; }
    }
}
