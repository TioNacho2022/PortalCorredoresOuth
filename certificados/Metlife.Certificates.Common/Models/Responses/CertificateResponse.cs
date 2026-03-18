namespace Metlife.Certificates.Common;

public class CertificateResponse
{
  public string? ClientAssertion { set; get; }
  public string? Name { set; get; }
  public string? ExpirationDate { set; get; }
  public string? Mensaje { set; get; }
  public string? Token_Type { set; get; }
  public string? Access_Token { set; get; }
  public DateTime Expires_In { set; get; }
  public DateTime Ext_expires_In { set; get; }
}
