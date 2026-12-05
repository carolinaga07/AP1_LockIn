
using Lock_In.Core.DTO;
using Lock_In.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Lock_In.Infrastructure.Services;

public sealed class SincronizacionPenalizacionesService
{
    private readonly IDbContextFactory<Contexto> _contextFactory;
    private readonly RegistroApiClient _registroApi;
    private readonly ILogger<SincronizacionPenalizacionesService> _logger;

    public SincronizacionPenalizacionesService(
        IDbContextFactory<Contexto> contextFactory,
        RegistroApiClient registroApi,
        ILogger<SincronizacionPenalizacionesService> logger)
    {
        _contextFactory = contextFactory;
        _registroApi = registroApi;
        _logger = logger;
    }

    public async Task<int> SincronizarPendientesAsync(
        CancellationToken cancellationToken = default)
    {
        await using var contexto =
            await _contextFactory.CreateDbContextAsync(
                cancellationToken);

        var pendientes = await contexto.PerdidasLlaves
            .Include(p => p.Estudiante)
            .Where(p => !p.EnviadaRegistro)
            .Where(p => p.ProximoIntento == null ||
                        p.ProximoIntento <= DateTime.UtcNow)
            .OrderBy(p => p.PerdidaLlaveId)
            .Take(20)
            .ToListAsync(cancellationToken);

        int enviados = 0;

        foreach (var perdida in pendientes)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                var datos = new CrearPenalizacionRegistroDto
                {
                    OrigenId = perdida.OrigenId,
                    Matricula = perdida.Estudiante.Matricula,
                    Motivo = "Perdida de llave de casillero",
                    NumeroPerdida = perdida.NumeroPerdida,
                    Monto = perdida.Monto,
                    Moneda = "DOP"
                };

                var respuesta =
                    await _registroApi.CrearPenalizacionAsync(
                        datos,
                        cancellationToken);

                if (respuesta.OrigenId != perdida.OrigenId)
                {
                    throw new InvalidOperationException(
                        "Registro.API devolvió un OrigenId diferente.");
                }

                perdida.EnviadaRegistro = true;
                perdida.FechaEnvio = DateTime.UtcNow;
                perdida.PenalizacionRegistroId = respuesta.Id;
                perdida.UltimoError = null;
                perdida.ProximoIntento = null;

                await contexto.SaveChangesAsync(
                    cancellationToken);

                enviados++;
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                perdida.IntentosEnvio++;

                perdida.UltimoError =
                    ex.Message.Length > 1000
                        ? ex.Message[..1000]
                        : ex.Message;

                int minutos = Math.Min(
                    60,
                    (int)Math.Pow(
                        2,
                        Math.Min(perdida.IntentosEnvio, 6)));

                perdida.ProximoIntento =
                    DateTime.UtcNow.AddMinutes(minutos);

                _logger.LogWarning(
                    ex,
                    "No se pudo sincronizar la pérdida {Id}",
                    perdida.PerdidaLlaveId);

                await contexto.SaveChangesAsync(
                    cancellationToken);
            }
        }

        return enviados;
    }
}
