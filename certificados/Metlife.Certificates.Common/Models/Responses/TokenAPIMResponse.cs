namespace Metlife.Certificates.Common;

public class TokenAPIMResponse
{
  public string? token_type { set; get; }
  public string? access_token { set; get; }
  public int expires_in { set; get; }
  public int ext_expires_in { set; get; }
}
