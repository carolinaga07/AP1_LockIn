using Microsoft.Extensions.Logging;

namespace Lock_In.Infrastructure.Services;

public class NotificacionesTiempoRealService(
    ILogger<NotificacionesTiempoRealService> logger)
{
    public event Func<string, Task>? NotificacionCreada;

    public async Task NotificarUsuario(string usuarioId)
    {
        var manejadores = NotificacionCreada;

        if (manejadores is null)
            return;

        foreach (Func<string, Task> manejador
            in manejadores.GetInvocationList())
        {
            try
            {
                await manejador(usuarioId);
            }
            catch (Exception ex)
            {
                logger.LogWarning(
                    ex,
                    "Error al notificar en tiempo real al usuario {UsuarioId}",
                    usuarioId);
            }
        }
    }
}