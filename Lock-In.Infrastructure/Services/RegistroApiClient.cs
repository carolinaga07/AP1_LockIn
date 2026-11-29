
using Lock_In.Core.DTO;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Lock_In.Infrastructure.Services;

public sealed class RegistroApiClient
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public RegistroApiClient(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;

        _apiKey = configuration["RegistroApi:ApiKey"]
            ?? throw new InvalidOperationException(
                "No se configuró RegistroApi:ApiKey.");

        if (string.IsNullOrWhiteSpace(_apiKey))
        {
            throw new InvalidOperationException(
                "La API Key de Registro.API está vacía.");
        }
    }

    public async Task<PenalizacionRegistroRespuestaDto>
        CrearPenalizacionAsync(
            CrearPenalizacionRegistroDto datos,
            CancellationToken cancellationToken = default)
    {
        using var solicitud = new HttpRequestMessage(
            HttpMethod.Post,
            "api/penalizaciones");

        solicitud.Headers.Add("X-API-Key", _apiKey);

        solicitud.Content = JsonContent.Create(datos);

        using var respuesta = await _httpClient.SendAsync(
            solicitud,
            cancellationToken);

        if (respuesta.StatusCode == HttpStatusCode.Conflict)
        {
            throw new InvalidOperationException(
                "Registro.API detectó un conflicto con el OrigenId.");
        }

        respuesta.EnsureSuccessStatusCode();

        var penalizacion =
            await respuesta.Content.ReadFromJsonAsync<
                PenalizacionRegistroRespuestaDto>(
                    cancellationToken: cancellationToken);

        return penalizacion
            ?? throw new JsonException(
                "Registro.API devolvió una respuesta vacía.");
    }


    public async Task<EstadoPenalizacionRegistroDto?>
        ConsultarPenalizacionAsync(
            int penalizacionId,
            CancellationToken cancellationToken = default)
    {
        using var solicitud = new HttpRequestMessage(
            HttpMethod.Get,
            $"api/penalizaciones/{penalizacionId}");

        // Reutilizamos la API Key configurada en el constructor.
        solicitud.Headers.Add("X-API-Key", _apiKey);

        using var respuesta = await _httpClient.SendAsync(
            solicitud,
            cancellationToken);

        respuesta.EnsureSuccessStatusCode();

        return await respuesta.Content
            .ReadFromJsonAsync<EstadoPenalizacionRegistroDto>(
                cancellationToken: cancellationToken)
            ?? throw new JsonException(
                "Registro.API devolvió una respuesta vacía.");
    }

}
