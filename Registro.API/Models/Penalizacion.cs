using System.ComponentModel.DataAnnotations;

namespace Registro.API.Models;

public class Penalizacion
{
    [Key]
    public int Id { get; set; }

    public Guid OrigenId { get; set; }

    [Required]
    [MaxLength(30)]
    public string Matricula { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)]
    public string Motivo { get; set; } = string.Empty;

    public int NumeroPerdida { get; set; }

    public decimal Monto { get; set; }

    [MaxLength(3)]
    public string Moneda { get; set; } = "DOP";

    public EstadoPenalizacion Estado { get; set; }
        = EstadoPenalizacion.Pendiente;

    public DateTimeOffset FechaCreacion { get; set; }
        = DateTimeOffset.UtcNow;

    public DateTimeOffset? FechaPago { get; set; }

    public DateTimeOffset? FechaAnulacion { get; set; }

    [MaxLength(500)]
    public string? MotivoAnulacion { get; set; }
}