using Metlife.Certificates.Common;
using Metlife.Certificates.Infrastructure;
using Microsoft.Extensions.Configuration;

namespace Metlife.Certificates.Application;

public class AccessTokenUseCase : IAccessTokenUseCase
{
    private readonly IAPIMService _aPIMService;
    private readonly IConfiguration _config;

    public AccessTokenUseCase(IAPIMService aPIMService, IConfiguration config)
    {
        _aPIMService = aPIMService;
        _config = config;
    }
    public async Task<accessTokenDto> GetAccessToken(CertificateDto certificate, string clientId, string scope)
    {
        CertificateDetailModel certificateDetailModel = new();
        var login_section = _config.GetSection("loginMicrosoft");

        ApimRequest req = new()
        {
            client_assertion = certificate.ClientAssertion,
            client_assertion_type = login_section.GetValue<string>("client_assertion_type"),
            client_id = clientId,
            grant_type = login_section.GetValue<string>("grandtype"),
            scope = scope
        };
        var retorno = await _aPIMService.PostAPIM(req);

        certificateDetailModel.AccessToken = new()
        {
            access_token = retorno.access_token,
            expires_in = DateTime.UtcNow.AddSeconds(retorno.expires_in),
            ext_expires_in = DateTime.UtcNow.AddSeconds(retorno.ext_expires_in),
            token_type = retorno.token_type
        };

        return certificateDetailModel.AccessToken;
    }
}
