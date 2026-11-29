
using Lock_In.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Lock_In.BackgroundServices;

public sealed class SincronizacionPenalizacionesWorker
    : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<SincronizacionPenalizacionesWorker> _logger;

    public SincronizacionPenalizacionesWorker(
        IServiceScopeFactory scopeFactory,
        ILogger<SincronizacionPenalizacionesWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(
            TimeSpan.FromSeconds(30));

        try
        {
            // Primera sincronización al iniciar.
            await SincronizarAsync(stoppingToken);

            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                await SincronizarAsync(stoppingToken);
            }
        }
        catch (OperationCanceledException)
            when (stoppingToken.IsCancellationRequested)
        {
            // Apagado normal de la aplicación.
        }
    }


    private async Task SincronizarAsync(
        CancellationToken cancellationToken)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();

            // 1. Enviar penalizaciones pendientes.
            var servicioEnvio = scope.ServiceProvider
                .GetRequiredService<SincronizacionPenalizacionesService>();

            int enviadas = await servicioEnvio
                .SincronizarPendientesAsync(cancellationToken);

            if (enviadas > 0)
            {
                _logger.LogInformation(
                    "Se enviaron {Cantidad} penalizaciones a Registro.API.",
                    enviadas);
            }

            // 2. Consultar los estados de las penalizaciones enviadas.
            var servicioEstados = scope.ServiceProvider
                .GetRequiredService<SincronizacionEstadosPenalizacionesService>();

            int actualizadas = await servicioEstados
                .SincronizarEstadosAsync(cancellationToken);

            if (actualizadas > 0)
            {
                _logger.LogInformation(
                    "Se actualizaron {Cantidad} estados de penalizaciones.",
                    actualizadas);
            }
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
                "Error durante la sincronización con Registro.API.");
        }
    }

}
