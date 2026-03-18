using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using CreateClientAssetion;
using Metlife.Certificates.Application;
using Metlife.Certificates.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Metlife.Certificates.Cli;

public class App : IApp
{
    private readonly ILogger<App> _logger;
    private readonly IConfiguration _config;
    private readonly IAPIMService _aPIMService;
    private readonly ICertificateUseCase _certificateUseCase;
    private readonly IAccessTokenUseCase _accessTokenUseCase;

    public App(ILogger<App> logger,
               IConfiguration config,
               IAPIMService aPIMService,
               ICertificateUseCase certificateUseCase,
               IAccessTokenUseCase accessTokenUseCase)
    {
        _logger = logger;
        _config = config;
        _aPIMService = aPIMService;
        _certificateUseCase = certificateUseCase;
        _accessTokenUseCase = accessTokenUseCase;
    }

    public async Task Run(string[] args)
    {
        string project = "";
        string channel = "";
        string environment = "";
        // Console.WriteLine("Start Certificate");
        if (args.Contains("--help"))
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine("Para la correcta ejecución debes agregar los siguientes argumentos:");
            stringBuilder.AppendLine("-p : Donde debe venir el proyecto a utilizar");
            stringBuilder.AppendLine("-c : Donde debe venir el channel a utilizar si el proyecto solo tiene un channel se debe escribir internal");
            stringBuilder.AppendLine("-e : Donde debe venir el environment a utilizar ejemplo: dev, qa, prod");
            stringBuilder.AppendLine("Si quieres saber cuales son las opciones existentes debes agregar un? luego del argumento ejemplo -p ?");
            stringBuilder.AppendLine("ejemplo Metlife.Certificates.CLI -p dpsonline -c internal -e qa");
            Console.WriteLine(stringBuilder);
        }
        else
        {
            if (args.Length == 0 || !args.Contains("-p") || !args.Contains("-c") || !args.Contains("-e"))
            {
                Console.WriteLine("No se encuentran todos los argumentos favor utilizar --help para revisar utilizacion");
            }
            else
            {
                for (int i = 0; i < args.Length; i++)
                {
                    switch (args[i].ToString())
                    {
                        case "-p":
                            if (args[i + 1].Contains("?"))
                            {
                                var certifcate_secion = _config.GetSection("Certificates");
                                var projects = certifcate_secion.GetChildren().First();
                                foreach (var item in projects.GetChildren())
                                {
                                    Console.WriteLine(item.Key);
                                }
                                continue;
                            }
                            else
                            {
                                project = args[i + 1].ToString();
                            }
                            break;
                        case "-c":
                            if (args[i + 1].Contains("?"))
                            {
                                var certifcate_secion = _config.GetSection("Certificates").GetChildren().First();
                                var projec_section = certifcate_secion.GetSection(project.ToLower());
                                var channels_sections = projec_section.GetSection("channels").GetChildren();
                                var channels = channels_sections.FirstOrDefault();
                                foreach (var item in channels.GetChildren())
                                {
                                    Console.WriteLine(item.Key);
                                }
                                continue;
                            }
                            else
                            {
                                channel = args[i + 1].ToString();
                            }

                            break;
                        case "-e":
                            if (args[i + 1].Contains("?"))
                            {
                                StringBuilder stringBuilder = new StringBuilder();
                                stringBuilder.AppendLine("dev");
                                stringBuilder.AppendLine("qa");
                                stringBuilder.AppendLine("prod");
                                Console.WriteLine(stringBuilder);
                                continue;
                            }
                            else
                            {
                                environment = args[i + 1].ToString();
                            }
                            break;
                    }
                }
                CertificateDetailModel certificateDetailModel = new CertificateDetailModel();
                accessTokenPayload certificatePayload = new()
                {
                    project = project,
                    channel = channel,
                    environment = environment,
                };
                var certificate_section = _config.GetSection("Certificates").GetChildren().First(); //_config.GetSection("Certificates");
                var project_section = certificate_section.GetSection(certificatePayload.project.ToLower());
                var scope_section = project_section.GetSection("scope");

                var scope = scope_section.GetValue<string>(certificatePayload.environment.ToLower());
                var folder = project_section.GetValue<string>("folder");
                // var eai = project_section.GetValue<string>("eai");
                var canal_section = project_section.GetSection("channels").GetChildren().FirstOrDefault();
                var channel_section = canal_section!.GetSection(certificatePayload.channel.ToLower());
                var certificado_section = project_section.GetSection("certificado");
                var certificateName = certificado_section.GetValue<string>(certificatePayload.environment.ToLower())!;
                var clientId = channel_section.GetValue<string>(certificatePayload.environment.ToLower())!;
                var password = project_section.GetValue<string>("pass")!;
                try
                {
                    certificateDetailModel.Certificate = await _certificateUseCase.CreateCertificate(certificatePayload, scope, folder, certificateName, clientId, password);
                    certificateDetailModel.AccessToken = await _accessTokenUseCase.GetAccessToken(certificateDetailModel.Certificate!, clientId, scope!);

                    Console.WriteLine("CLIENT_ASSERTION: " + JsonSerializer.Serialize(certificateDetailModel.Certificate));
                    Console.WriteLine("ACCESS_TOKEN: " + JsonSerializer.Serialize(certificateDetailModel.AccessToken));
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
                    Console.WriteLine(JsonSerializer.Serialize("CLIENT_ASSERTION: " + JsonSerializer.Serialize(certificateDetailModel.Certificate)));
                }
            }
        }
    }
}
