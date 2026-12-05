using System;
using System.Collections.Generic;
using System.Text;
using Lock_In.Core.DTO;

namespace Lock_In.Infrastructure.Services;
public interface IReportesService
{
    Task<ReporteGeneralDto> ObtenerReporteGeneralAsync(int anio);
}
