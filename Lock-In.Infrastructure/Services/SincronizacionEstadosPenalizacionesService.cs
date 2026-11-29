
using Lock_In.Core.Enums;
using Lock_In.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Lock_In.Infrastructure.Services;

public sealed class SincronizacionEstadosPenalizacionesService
{
    private readonly IDbContextFactory<Contexto> _contextFactory;
    private readonly RegistroApiClient _registroApi;
    private readonly ILogger<SincronizacionEstadosPenalizacionesService> _logger;

    public SincronizacionEstadosPenalizacionesService(
        IDbContextFactory<Contexto> contextFactory,
        RegistroApiClient registroApi,
        ILogger<SincronizacionEstadosPenalizacionesService> logger)
    {
        _contextFactory = contextFactory;
        _registroApi = registroApi;
        _logger = logger;
    }

    public async Task<int> SincronizarEstadosAsync(
        CancellationToken cancellationToken = default)
    {
        await using var contexto =
            await _contextFactory.CreateDbContextAsync(cancellationToken);


        var ahora = DateTime.UtcNow;
        var limiteConsulta = ahora.AddMinutes(-5);

        var penalizaciones = await contexto.PerdidasLlaves
            .Where(p =>
                p.EnviadaRegistro &&
                p.PenalizacionRegistroId != null &&
                (p.EstadoRegistro == null ||
                 p.EstadoRegistro == EstadoPenalizacionRegistro.Pendiente) &&
                (p.UltimaConsultaRegistro == null ||
                 p.UltimaConsultaRegistro <= limiteConsulta))
            .OrderBy(p => p.UltimaConsultaRegistro)
            .Take(20)
            .ToListAsync(cancellationToken);


        int actualizadas = 0;

        foreach (var perdida in penalizaciones)
        {
            try
            {
                var respuesta = await _registroApi.ConsultarPenalizacionAsync(
                    perdida.PenalizacionRegistroId!.Value,
                    cancellationToken);

                if (respuesta is null || respuesta.OrigenId != perdida.OrigenId)
                {
                    _logger.LogWarning(
                        "La penalización externa {Id} no coincide con el origen local.",
                        perdida.PenalizacionRegistroId);
                    continue;
                }

                if (!Enum.IsDefined(
                    typeof(EstadoPenalizacionRegistro),
                    respuesta.Estado))
                {
                    _logger.LogWarning(
                        "Estado desconocido {Estado} en penalización {Id}.",
                        respuesta.Estado,
                        respuesta.Id);
                    continue;
                }

                perdida.EstadoRegistro =
                    (EstadoPenalizacionRegistro)respuesta.Estado;

                perdida.FechaPagoRegistro = respuesta.FechaPago;
                perdida.FechaAnulacionRegistro = respuesta.FechaAnulacion;
                perdida.UltimaConsultaRegistro = DateTime.UtcNow;

                await contexto.SaveChangesAsync(cancellationToken);

                actualizadas++;
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error consultando penalización externa {Id}.",
                    perdida.PenalizacionRegistroId);
            }
        }

        return actualizadas;
    }
}
