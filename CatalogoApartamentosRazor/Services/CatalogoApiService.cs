using System.Net;
using System.Text.Json;
using CatalogoApartamentosRazor.Configuracion;
using CatalogoApartamentosRazor.Models;
using Microsoft.Extensions.Options;

namespace CatalogoApartamentosRazor.Services;

// Clase de servicios que se comunica con la Web API de ASP.NET Core.
// Recibe por inyección de dependencias el HttpClient y la sección "CatalogoApi" de appsettings.json.
public class CatalogoApiService : ICatalogoApiService
{
    private readonly HttpClient _http;
    private readonly ILogger<CatalogoApiService> _logger;

    public CatalogoApiService(
        HttpClient http,
        IOptions<CatalogoApiOptions> opciones,
        ILogger<CatalogoApiService> logger)
    {
        _http = http;
        _logger = logger;

        // Las rutas relativas, como "api/apartamentos", se combinan con esta dirección.
        _http.BaseAddress = new Uri(opciones.Value.BaseUrl);
        _http.Timeout = TimeSpan.FromSeconds(opciones.Value.TiempoEsperaSegundos);
    }

    // GET api/residenciales
    public async Task<IReadOnlyList<Residencial>> ObtenerResidencialesAsync(CancellationToken cancelacion = default)
    {
        using var respuesta = await EnviarAsync(() => _http.GetAsync("api/residenciales", cancelacion), cancelacion);
        await ComprobarRespuestaAsync(respuesta, cancelacion);
        return await LeerJsonAsync<List<Residencial>>(respuesta, cancelacion);
    }

    // GET api/apartamentos
    public async Task<IReadOnlyList<Apartamento>> ObtenerApartamentosAsync(CancellationToken cancelacion = default)
    {
        using var respuesta = await EnviarAsync(() => _http.GetAsync("api/apartamentos", cancelacion), cancelacion);
        await ComprobarRespuestaAsync(respuesta, cancelacion);
        return await LeerJsonAsync<List<Apartamento>>(respuesta, cancelacion);
    }

    // GET api/apartamentos/{id}. Devuelve null cuando la API responde 404.
    public async Task<Apartamento?> ObtenerApartamentoAsync(int id, CancellationToken cancelacion = default)
    {
        using var respuesta = await EnviarAsync(() => _http.GetAsync($"api/apartamentos/{id}", cancelacion), cancelacion);
        if (respuesta.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        await ComprobarRespuestaAsync(respuesta, cancelacion);
        return await LeerJsonAsync<Apartamento>(respuesta, cancelacion);
    }

    // POST api/apartamentos. La API responde 201 con el apartamento y su nuevo ID.
    public async Task<Apartamento> CrearApartamentoAsync(Apartamento apartamento, CancellationToken cancelacion = default)
    {
        using var respuesta = await EnviarAsync(
            () => _http.PostAsJsonAsync("api/apartamentos", apartamento, cancelacion), cancelacion);
        await ComprobarRespuestaAsync(respuesta, cancelacion);

        var creado = await LeerJsonAsync<Apartamento>(respuesta, cancelacion);
        _logger.LogInformation("Se registró el apartamento {Numero} con el ID {Id}.", creado.Numero, creado.Id);
        return creado;
    }

    // PUT api/apartamentos/{id}. Devuelve false cuando el apartamento ya no existe.
    public async Task<bool> ActualizarApartamentoAsync(int id, Apartamento apartamento, CancellationToken cancelacion = default)
    {
        using var respuesta = await EnviarAsync(
            () => _http.PutAsJsonAsync($"api/apartamentos/{id}", apartamento, cancelacion), cancelacion);
        if (respuesta.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        await ComprobarRespuestaAsync(respuesta, cancelacion);
        _logger.LogInformation("Se actualizó el apartamento {Id}.", id);
        return true;
    }

    // DELETE api/apartamentos/{id}. Devuelve false cuando el apartamento ya no existe.
    public async Task<bool> EliminarApartamentoAsync(int id, CancellationToken cancelacion = default)
    {
        using var respuesta = await EnviarAsync(() => _http.DeleteAsync($"api/apartamentos/{id}", cancelacion), cancelacion);
        if (respuesta.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        await ComprobarRespuestaAsync(respuesta, cancelacion);
        _logger.LogInformation("Se eliminó el apartamento {Id}.", id);
        return true;
    }

    // Convierte los fallos de red en un mensaje que las páginas pueden mostrar.
    private async Task<HttpResponseMessage> EnviarAsync(Func<Task<HttpResponseMessage>> solicitud, CancellationToken cancelacion)
    {
        try
        {
            return await solicitud();
        }
        catch (HttpRequestException error)
        {
            _logger.LogWarning(error, "No se pudo conectar con la API en {Direccion}.", _http.BaseAddress);
            throw new CatalogoApiException(
                $"No se pudo conectar con la API en {_http.BaseAddress}. Comprueba que esté en ejecución.", error);
        }
        catch (TaskCanceledException error) when (!cancelacion.IsCancellationRequested)
        {
            // Si la solicitud del navegador no se canceló, el HttpClient agotó el tiempo de espera.
            _logger.LogWarning(error, "La API no respondió a tiempo.");
            throw new CatalogoApiException("La API tardó demasiado en responder. Inténtalo de nuevo.", error);
        }
    }

    private static async Task<T> LeerJsonAsync<T>(HttpResponseMessage respuesta, CancellationToken cancelacion)
    {
        try
        {
            return await respuesta.Content.ReadFromJsonAsync<T>(cancelacion)
                ?? throw new CatalogoApiException("La API devolvió una respuesta vacía.");
        }
        catch (Exception error) when (error is JsonException or NotSupportedException)
        {
            throw new CatalogoApiException("La respuesta de la API no tiene el formato esperado.", error);
        }
    }

    // Si la API respondió con un error, lanza una excepción con el mensaje que envió.
    private static async Task ComprobarRespuestaAsync(HttpResponseMessage respuesta, CancellationToken cancelacion)
    {
        if (respuesta.IsSuccessStatusCode)
        {
            return;
        }

        string? mensaje = await LeerMensajeDeErrorAsync(respuesta, cancelacion);
        throw new CatalogoApiException(mensaje ?? $"La API respondió con el código {(int)respuesta.StatusCode}.");
    }

    // La API envía texto, como "El residencial indicado no existe.", o un ProblemDetails en JSON.
    private static async Task<string?> LeerMensajeDeErrorAsync(HttpResponseMessage respuesta, CancellationToken cancelacion)
    {
        if ((int)respuesta.StatusCode >= 500)
        {
            return null;
        }

        string contenido = await respuesta.Content.ReadAsStringAsync(cancelacion);
        if (string.IsNullOrWhiteSpace(contenido))
        {
            return null;
        }

        if (respuesta.Content.Headers.ContentType?.MediaType?.Contains("json") != true)
        {
            return contenido.Length <= 300 ? contenido.Trim() : null;
        }

        try
        {
            using var documento = JsonDocument.Parse(contenido);
            var raiz = documento.RootElement;

            if (raiz.ValueKind == JsonValueKind.String)
            {
                return raiz.GetString();
            }

            if (raiz.ValueKind == JsonValueKind.Object)
            {
                // ValidationProblemDetails: { "errors": { "Numero": ["…"] } }
                if (raiz.TryGetProperty("errors", out var errores) && errores.ValueKind == JsonValueKind.Object)
                {
                    foreach (var campo in errores.EnumerateObject())
                    {
                        if (campo.Value.ValueKind == JsonValueKind.Array && campo.Value.GetArrayLength() > 0)
                        {
                            return campo.Value[0].GetString();
                        }
                    }
                }

                if (raiz.TryGetProperty("detail", out var detalle) && detalle.ValueKind == JsonValueKind.String)
                {
                    return detalle.GetString();
                }

                if (raiz.TryGetProperty("title", out var titulo) && titulo.ValueKind == JsonValueKind.String)
                {
                    return titulo.GetString();
                }
            }
        }
        catch (JsonException)
        {
            // Si el JSON no es válido se usa el mensaje genérico.
        }

        return null;
    }
}
