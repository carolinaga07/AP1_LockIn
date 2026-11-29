using System;
using System.Collections.Generic;
using System.Text;

namespace Lock_In.Core.DTO;

public class PenalizacionRegistroRespuestaDto
{
    public int Id { get; set; }
    public Guid OrigenId { get; set; }
    public string Matricula { get; set; } = string.Empty;
    public int NumeroPerdida { get; set; }
    public decimal Monto { get; set; }
    public string Moneda { get; set; } = string.Empty;
}
