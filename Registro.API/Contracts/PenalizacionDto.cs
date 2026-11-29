using System.ComponentModel.DataAnnotations;
using Registro.API.Models;

namespace Registro.API.Contracts;

public sealed class CrearPenalizacionDto
{
    public Guid OrigenId { get; set; }

    [Required]
    [MaxLength(30)]
    public string Matricula { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)]
    public string Motivo { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int NumeroPerdida { get; set; }

    [Range(typeof(decimal), "0.01", "999999999999.99")]
    public decimal Monto { get; set; }

    [Required]
    [RegularExpression("^[A-Z]{3}$")]
    public string Moneda { get; set; } = "DOP";
}

public sealed class AnularPenalizacionDto
{
    [Required]
    [MaxLength(500)]
    public string Motivo { get; set; } = string.Empty;
}

public sealed record PenalizacionRespuestaDto(
    int Id,
    Guid OrigenId,
    string Matricula,
    string Motivo,
    int NumeroPerdida,
    decimal Monto,
    string Moneda,
    EstadoPenalizacion Estado,
    DateTimeOffset FechaCreacion,
    DateTimeOffset? FechaPago,
    DateTimeOffset? FechaAnulacion,
    string? MotivoAnulacion
);

public static class PenalizacionMapper
{
    public static PenalizacionRespuestaDto ToDto(
        this Penalizacion p)
    {
        return new PenalizacionRespuestaDto(
            p.Id,
            p.OrigenId,
            p.Matricula,
            p.Motivo,
            p.NumeroPerdida,
            p.Monto,
            p.Moneda,
            p.Estado,
            p.FechaCreacion,
            p.FechaPago,
            p.FechaAnulacion,
            p.MotivoAnulacion
        );
    }
}