namespace Metlife.Certificates.Common;

public class accessTokenResponse
{
  public string? Token_Type { set; get; }
  public DateTime Expires_In { set; get; }
  public DateTime Ext_Expires_In { set; get; }
  public string? Access_Token { set; get; }
}
