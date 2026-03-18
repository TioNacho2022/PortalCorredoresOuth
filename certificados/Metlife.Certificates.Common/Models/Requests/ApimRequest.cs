namespace Metlife.Certificates.Common;

public class ApimRequest
{
  public string? grant_type { get; set; }
  public string? client_id { get; set; }
  public string? scope { get; set; }
  public string? client_assertion_type { get; set; }
  public string? client_assertion { get; set; }
}
