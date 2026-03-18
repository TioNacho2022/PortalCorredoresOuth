using System.Security.Cryptography.X509Certificates;
using CreateClientAssetion;
using Metlife.Certificates.Common;
using Microsoft.Extensions.Configuration;

namespace Metlife.Certificates.Application;

public class CertificateUseCase : ICertificateUseCase
{
    private readonly IConfiguration _config;

    public CertificateUseCase(IConfiguration config)
    {
        _config = config;
    }

    public async Task<CertificateDto> CreateCertificate(accessTokenPayload payload, string scope, string folder, string certificateName, string clientId, string password)
    {
        CertificateDetailModel certificateDetailModel = new();
        var project = payload.project;
        var channel = payload.channel;
        var environment = payload.environment;

        string tenantId = _config.GetValue<string>("TenantId")!;
        try
        {
            string certificatePath = Path.Combine(folder!, certificateName);
            var certificate = new X509Certificate2(certificatePath, password);
            var mensaje = "";
            if (certificate.NotAfter < DateTime.UtcNow)
            {
                mensaje = "El certificado ha expirado";
            }
            if (certificate.NotAfter < DateTime.UtcNow.AddDays(30))
            {
                mensaje = $"Advertencia el Certificado expirará pronto";//{certificate.NotAfter:dd-MM-yyyy}
            }
            certificateDetailModel.Certificate = new()
            {
                Name = certificate.FriendlyName == "" ? certificateName : certificate.FriendlyName,
                ClientAssertion = ClientAssertionHelper.GetSignedClientAssertion(certificate, tenantId, clientId),
                ExpirationDate = certificate.NotAfter.ToShortDateString(),
                Mensaje = mensaje
            };
        }
        catch (Exception ex)
        {
            certificateDetailModel.Certificate = new()
            {
                Name = Path.Combine(AppContext.BaseDirectory, "Certificates", folder!, certificateName),
                ClientAssertion = "",
                ExpirationDate = "",
                Mensaje = ex.Message + " " + ex.InnerException
            };
        }
        return certificateDetailModel.Certificate;
    }
}
