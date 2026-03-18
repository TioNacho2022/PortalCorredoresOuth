using Metlife.Certificates.Common;


namespace Metlife.Certificates.Infrastructure;

public interface IAPIMService
{
    Task<TokenAPIMResponse> PostAPIM(ApimRequest apimRequest);
}
