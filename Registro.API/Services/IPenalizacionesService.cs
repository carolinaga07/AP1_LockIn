using Registro.API.Contracts;
using Registro.API.Models;

namespace Registro.API.Services;

public enum ResultadoOperacion
{
    Exito,
    NoEncontrado,
    Conflicto,
    Error
}

public sealed record ResultadoServicio<T>(
    ResultadoOperacion Estado,
    T? Datos = default,
    string? Mensaje = null,
    bool Creado = false
);

public interface IPenalizacionesService
{
    Task<ResultadoServicio<PenalizacionRespuestaDto>> CrearAsync(
        CrearPenalizacionDto dto,
        CancellationToken cancellationToken = default);

    Task<List<PenalizacionRespuestaDto>> ObtenerAsync(
        CancellationToken cancellationToken = default);

    Task<PenalizacionRespuestaDto?> BuscarAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<List<PenalizacionRespuestaDto>> PorMatriculaAsync(
        string matricula,
        CancellationToken cancellationToken = default);

    Task<ResultadoServicio<PenalizacionRespuestaDto>> PagarAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<ResultadoServicio<PenalizacionRespuestaDto>> AnularAsync(
        int id,
        string motivo,
        CancellationToken cancellationToken = default);
}