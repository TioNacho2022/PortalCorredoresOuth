using System.Text;
using System.Text.Json;
using Metlife.Certificates.Common;
using System.Net.Http.Headers;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;



namespace Metlife.Certificates.Infrastructure;

public class ApiProvider
{
    /// <summary>
    /// Diccionario que mantiene las instancias de HttpClient configuradas para cada servicio.
    /// La clave es el nombre del servicio definido en la configuración.
    /// </summary>
    private readonly Dictionary<string, HttpClient> _httpClients;
    /// <summary>
    /// Opciones de serialización JSON utilizadas para la serialización/deserialización de requests y responses.
    /// </summary>
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly ILogger<ApiProvider> _logger;
    private readonly IConfiguration _config;
    private readonly List<ServiceSetting> _settings;

    public ApiProvider(ILogger<ApiProvider> logger, IHttpClientFactory httpClientFactory, IConfiguration config)
    {
        _settings = config.GetSection("ServiceSettings").Get<List<ServiceSetting>>()
       ?? throw new ArgumentNullException(nameof(config), "ServiceSettings section is missing");
        _logger = logger;
        _config = config;
        _httpClients = [];
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };
        ConfigureHttpClients(httpClientFactory);
    }

    private void ConfigureHttpClients(IHttpClientFactory httpClientFactory)
    {
        foreach (var setting in _settings)
        {
            try
            {
                var client = httpClientFactory.CreateClient();
                client.BaseAddress = new Uri(setting.Url!);

                ConfigureClientSecurity(client, setting.Security!);
                ConfigureClientHeaders(client, setting.Headers!);
                ConfigureClientQueryParameters(client, setting.QueryParameters!);
                //ConfigureClientTimeouts(client, setting.ResponseTimeout);

                _httpClients[setting.Name!] = client;
            }
            catch (Exception ex)
            {
                // throw ex;
                throw new ArgumentException($"Error parsing error response from : {ex.Message}");
                //      new ExcepcionHttpRequest(
                //        $"Error processing request to {setting.Name}: {ex.Message}",
                //        serviceName: setting.Name,
                //        argInner: ex
                //    );
            }
        }
    }


    private static void ConfigureClientSecurity(HttpClient client, List<ValueSetting> securitySettings)
    {
        if (securitySettings != null)
        {
            foreach (var securitySetting in securitySettings)
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(securitySetting.Name!, securitySetting.Value);
            }
        }
    }

    private static void ConfigureClientHeaders(HttpClient client, List<ValueSetting> headers)
    {
        if (headers != null)
        {
            foreach (var header in headers)
            {
                if (header.Name!.Equals("Content-Type", StringComparison.OrdinalIgnoreCase))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(header.Value!));
                }
                else
                {
                    client.DefaultRequestHeaders.TryAddWithoutValidation(header.Name, header.Value);
                }
            }
        }
    }

    private static void ConfigureClientQueryParameters(HttpClient client, List<ValueSetting> queryParameters)
    {
        if (queryParameters != null)
        {
            foreach (var queryParameter in queryParameters)
            {
                client.DefaultRequestHeaders.Add(queryParameter.Name!, queryParameter.Value);
            }
        }
    }

    /// <summary>
    /// Crea un mensaje HTTP para peticiones con body (POST, PUT).
    /// </summary>
    /// <typeparam name="TRequest">Tipo de datos a enviar en el body</typeparam>
    /// <param name="method">Método HTTP</param>
    /// <param name="url">URL relativa del endpoint</param>
    /// <param name="requestData">Datos a enviar en el body</param>
    /// <param name="additionalHeaders">Headers adicionales opcionales</param>
    /// <returns>Mensaje HTTP configurado con el body serializado</returns>
    public HttpRequestMessage CreateHttpRequestWithBody<TRequest>(HttpMethod method,
                                                                  string url,
                                                                  TRequest requestData,
                                                                  Dictionary<string, string> additionalHeaders)
    {
        var request = new HttpRequestMessage(method, url);

        if (!Equals(requestData, default(TRequest)))
        {
            request.Content = new StringContent(JsonSerializer.Serialize(requestData, _jsonOptions), Encoding.UTF8, "application/json");
        }

        AddAdditionalHeaders(request, additionalHeaders);
        return request;
    }

    public HttpRequestMessage CreateHttpRequestWithBodyForm(HttpMethod method,
                                                            string url,
                                                            Dictionary<string, string> requestData,
                                                            Dictionary<string, string> additionalHeaders)
    {
        var request = new HttpRequestMessage(method, url);

        if (!Equals(requestData))
        {
            var content = new FormUrlEncodedContent(requestData);
            request.Content = content;
        }

        AddAdditionalHeaders(request, additionalHeaders);
        return request;
    }

    /// <summary>
    /// Agrega headers adicionales al mensaje HTTP.
    /// </summary>
    /// <param name="request">Mensaje HTTP al que se agregarán los headers</param>
    /// <param name="additionalHeaders">Diccionario de headers adicionales</param>
    private static void AddAdditionalHeaders(HttpRequestMessage request, Dictionary<string, string> additionalHeaders)
    {
        if (additionalHeaders != null)
        {
            foreach (var header in additionalHeaders)
            {
                request.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }
        }
    }
    /// <summary>
    /// Realiza una petición HTTP y procesa la respuesta.
    /// </summary>
    /// <typeparam name="TResponse">Tipo de dato esperado en la respuesta exitosa</typeparam>
    /// <typeparam name="TError">Tipo de error que implementa IApiErrorResponse</typeparam>
    /// <param name="request">Mensaje de la petición HTTP</param>
    /// <param name="serviceName">Nombre del servicio configurado</param>
    /// <returns>Resultado de la petición HTTP con los datos deserializados o información de error</returns>
    /// <exception cref="ExcepcionHttpRequest">Se lanza cuando hay un error en el procesamiento de la petición</exception>
    private async Task<accessTokenDto> SendRequestAsync(string url,
                                                        Dictionary<string, string> requestData)
    {
        accessTokenDto accessToken = new();
        try
        {
            using var client = new HttpClient();
            var content = new FormUrlEncodedContent(requestData);
            var response = await client.PostAsync(url, content);

            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                accessToken = JsonSerializer.Deserialize<accessTokenDto>(responseContent, _jsonOptions)!;
            }
            else
            {
                // try
                // {
                //     result.Error = JsonSerializer.Deserialize<TError>(responseContent, _jsonOptions);

                //     _logger.LogWarning($"Non-success status code from {serviceName}. Status: {response.StatusCode}, Error: {result.Error?.GetErrorMessage()}");
                // }
                // catch (JsonException ex)
                // {
                //     _logger.LogWarning($"Error parsing error response from {serviceName}: {responseContent}", ex);
                // }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError("Error parsing error response: {Message}", ex.Message);
            throw;
        }

        return accessToken;
    }

    /// <summary>
    /// Obtiene el cliente HTTP configurado para el servicio especificado.
    /// </summary>
    /// <param name="serviceName">Nombre del servicio</param>
    /// <returns>Cliente HTTP configurado</returns>
    /// <exception cref="ArgumentException">Se lanza cuando no se encuentra la configuración del servicio</exception>
    private HttpClient GetClient(string serviceName)
    {
        if (!_httpClients.TryGetValue(serviceName, out var client))
        {
            throw new ArgumentException($"No se encontró la configuración del servicio para {serviceName}");
        }
        return client;
    }
    public async Task<accessTokenDto> PostAsync<TRequest>(string url,
                                                          Dictionary<string, string> requestData,
                                                          Dictionary<string, string> additionalHeaders)
    {
        using var request = CreateHttpRequestWithBody(HttpMethod.Post, url, requestData, additionalHeaders);
        return await SendRequestAsync(url, requestData);
    }
}
