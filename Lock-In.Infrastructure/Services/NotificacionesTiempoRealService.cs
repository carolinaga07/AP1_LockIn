using Microsoft.Extensions.Logging;

namespace Lock_In.Infrastructure.Services;

public class NotificacionesTiempoRealService()
{
    public event Func<Task>? OnCasillerosActualizados;
    public event Func<string, Task>? NotificacionCreada;

    public async Task NotificarCasillerosActualizados()
    {
        if (OnCasillerosActualizados is null)
        {
            return;
        }

        foreach (var handler in OnCasillerosActualizados.GetInvocationList().Cast<Func<Task>>())
        {
            try
            {
                await handler();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en suscriptor de casilleros: {ex}");
            }
        }
    }

    public async Task NotificarUsuario(string usuarioId)
    {
        var manejadores = NotificacionCreada;

        if (manejadores is null)
            return;

        foreach (Func<string, Task> manejador
            in manejadores.GetInvocationList())
        {
            await manejador(usuarioId);
        }
    }
}