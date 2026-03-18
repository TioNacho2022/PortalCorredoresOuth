using Metlife.Certificates.Common;

namespace Metlife.Certificates.Application;

public interface ICertificateUseCase
{
    Task<CertificateDto> CreateCertificate(accessTokenPayload payload, string scope, string folder, string certificateName, string clientId, string password);
}
