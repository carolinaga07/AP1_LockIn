using Lock_In.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lock_In.Core.DTO;

public class PenalizacionConsultaDto
{
    public int PerdidaLlaveId { get; set; }
    public int? PenalizacionRegistroId { get; set; }

    public string Matricula { get; set; } = string.Empty;

    public int NumeroPerdida { get; set; }
    public decimal Monto { get; set; }

    public DateTime FechaRegistro { get; set; }

    public EstadoPenalizacionRegistro? EstadoRegistro { get; set; }

    public DateTime? FechaPagoRegistro { get; set; }
    public DateTime? FechaAnulacionRegistro { get; set; }

    public bool EnviadaRegistro { get; set; }
    public DateTime? UltimaConsultaRegistro { get; set; }
}
