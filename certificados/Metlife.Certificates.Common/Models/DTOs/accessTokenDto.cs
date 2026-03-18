namespace Metlife.Certificates.Common;

public class accessTokenDto
{
  public string? token_type { set; get; }
  public DateTime expires_in { set; get; }
  public DateTime ext_expires_in { set; get; }
  public string? access_token { set; get; }
}