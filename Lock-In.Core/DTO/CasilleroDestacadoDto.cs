using System;
using System.Collections.Generic;
using System.Text;

namespace Lock_In.Core.DTO
{
    public class CasilleroDestacadoDto
    {
        public int Posicion { get; set; }

        public int CasilleroId { get; set; }

        public int NumeroCasillero { get; set; }

        public int Fila { get; set; }

        public string EstadoActual { get; set; } = string.Empty;

        public int TotalSolicitudes { get; set; }
    }
}
