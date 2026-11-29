using System.Security.Cryptography;
using System.Text;

namespace Registro.API.Security;

public sealed class ApiKeyMiddleware
{
    private readonly RequestDelegate _next;
    private readonly byte[] _apiKey;

    public ApiKeyMiddleware(
        RequestDelegate next,
        IConfiguration configuration)
    {
        _next = next;

        var clave = configuration["Security:ApiKey"];

        if (string.IsNullOrWhiteSpace(clave))
        {
            throw new InvalidOperationException(
                "Debe configurar Security:ApiKey.");
        }

        _apiKey = Encoding.UTF8.GetBytes(clave);
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Solo protegemos los endpoints de negocio.
        if (!context.Request.Path.StartsWithSegments("/api"))
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(
                "X-API-Key", out var valor))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "API Key requerida."
            });
            return;
        }

        var recibida = Encoding.UTF8.GetBytes(valor.ToString());

        if (!CryptographicOperations.FixedTimeEquals(
                recibida, _apiKey))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "API Key inválida."
            });
            return;
        }

        await _next(context);
    }
}