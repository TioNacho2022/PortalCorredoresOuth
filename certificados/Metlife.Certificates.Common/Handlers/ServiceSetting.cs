namespace Metlife.Certificates.Common;

/// <summary>
/// Servicio externo configurado en appsettings
/// </summary>
public class ServiceSetting
{
    /// <summary>
    /// nombre del servicio
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// url del servicio
    /// </summary>
    public string? Url { get; set; }

    /// <summary>
    /// Web Hook donde recibir respuesta asincrona
    /// </summary>
    public string? CallbackUrlClientHook { get; set; }

    /// <summary>
    /// Configuración de seguridad (lista)
    /// </summary>
    public List<ValueSetting>? Security { get; set; }

    /// <summary>
    /// lista de headers
    /// </summary>
    public List<ValueSetting>? Headers { get; set; }

    /// <summary>
    /// lista de parametros de consulta
    /// </summary>
    public List<ValueSetting>? QueryParameters { get; set; }

    /// <summary>
    /// Configuracion de timeouts de las solicitudes HTTP
    /// </summary>
    public int ResponseTimeout { get; set; }
}
