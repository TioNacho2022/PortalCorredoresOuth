using Metlife.Certificates.Common;

namespace Metlife.Certificates.Application;

public interface IAccessTokenUseCase
{
    Task<accessTokenDto> GetAccessToken(CertificateDto certificate, string clientId, string scope);
}
