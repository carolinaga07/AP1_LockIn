using System;
using System.Collections.Generic;
using System.Text;

namespace Lock_In.Core.DTO
{
    public class ReporteGeneralDto
    {
        public int Anio { get; set; }

        public ResumenKpiLockInDto Kpis { get; set; } = new();

        public List<MovimientoMensualDto> MovimientosPorMes { get; set; } = [];

        public List<DistribucionEstadoDto> EstadoCasilleros { get; set; } = [];

        public List<DistribucionEstadoDto> EstadoLlaves { get; set; } = [];

        public List<CasilleroDestacadoDto> CasillerosDestacados { get; set; } = [];
    }
}
