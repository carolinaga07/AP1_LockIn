using Microsoft.Extensions.Logging;

namespace Lock_In.Infrastructure.Services;

public class NotificacionesTiempoRealService(
    ILogger<NotificacionesTiempoRealService> logger)
{
    public event Func<string, Task>? NotificacionCreada;

    public async Task NotificarUsuario(string usuarioId)
    {
        var manejadores = NotificacionCreada;

        Console.WriteLine(
            $"[NOTIFICACIONES] Destinatario: {usuarioId}");

        Console.WriteLine(
            $"[NOTIFICACIONES] Suscriptores: " +
            $"{manejadores?.GetInvocationList().Length ?? 0}");

        if (manejadores is null)
            return;

        foreach (Func<string, Task> manejador
            in manejadores.GetInvocationList())
        {
            await manejador(usuarioId);
        }
    }
}