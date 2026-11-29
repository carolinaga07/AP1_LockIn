using System;
using System.Collections.Generic;
using System.Text;

namespace Lock_In.Core.DTO;

public class EstadoPenalizacionRegistroDto
{
    public int Id { get; set; }

    public Guid OrigenId { get; set; }

    public int Estado { get; set; }

    public DateTime? FechaPago { get; set; }

    public DateTime? FechaAnulacion { get; set; }
}
