using System.Text.Json;
using Metlife.Certificates.Common;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;


namespace Metlife.Certificates.Infrastructure;

public class APIMService : IAPIMService
{
    private readonly IConfiguration _config;

    private readonly ILogger<APIMService> _logger;
    public APIMService(ILogger<APIMService> logger,
                         IConfiguration config)
    {
        _logger = logger;
        _config = config;
    }

    public async Task<TokenAPIMResponse> PostAPIM(ApimRequest apimRequest)
    {
        TokenAPIMResponse body = new();
        try
        {
            var json = JsonSerializer.Serialize(apimRequest);
            var sectionPayout = _config.GetSection("loginMicrosoft");
            var client = new HttpClient();
            var Headers = sectionPayout.GetSection("headers").Get<List<CustomHeadersDto>>()!;
            var baseUrl = sectionPayout.GetValue<string>("url")?.TrimEnd('/');

            using var request = new HttpRequestMessage(HttpMethod.Post, baseUrl);
            var formParams = new List<KeyValuePair<string, string>>
                {
                    new("grant_type", apimRequest.grant_type!),
                    new("client_id", apimRequest.client_id!), // reemplaza por valor real
                    new("scope", apimRequest.scope!),
                    new("client_assertion_type", apimRequest.client_assertion_type!),
                    new("client_assertion", apimRequest.client_assertion!) // tu token JWT aquí
                };
            request.Content = new FormUrlEncodedContent(formParams);

            var json1 = JsonSerializer.Serialize(request);
            _logger.LogInformation(json1);
            using var response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            var jsonResult = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<TokenAPIMResponse>(jsonResult);
            body = result!;
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError("La solicitud fue cancelada por timeout o interrupción. {Message}" + ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inesperado en SendRedemption {Message}" + ex.Message);
        }
        return body;
    }
}
