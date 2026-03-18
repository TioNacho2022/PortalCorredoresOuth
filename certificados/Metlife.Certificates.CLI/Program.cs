using Metlife.Certificates.Application;
using Metlife.Certificates.Cli;
using Metlife.Certificates.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;

public static class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            var builder = new ConfigurationBuilder();
            BuildConfig(builder);

            Log.Logger = new LoggerConfiguration()
                            .ReadFrom.Configuration(builder.Build()).Enrich
                                        .FromLogContext()
                                        .CreateLogger();

            Log.Logger.Information("Application Starting");
            var host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    services.AddTransient<IApp, App>();
                    services.AddTransient<IAPIMService, APIMService>();
                    services.AddTransient<IAccessTokenUseCase, AccessTokenUseCase>();
                    services.AddTransient<ICertificateUseCase, CertificateUseCase>();
                    services.AddTransient<ApiProvider>();
                })
                .UseSerilog()
                .Build();

            var svc = ActivatorUtilities.CreateInstance<App>(host.Services);

            await svc.Run(args);

            Log.Logger.Information("Application Finishing");
            Environment.Exit(0);
        }
        catch (Exception ex)
        {
            Log.Logger.Error("Application has Stopping with error ", ex.Message);
            Environment.Exit(1);
        }
    }

    static void BuildConfig(IConfigurationBuilder builder)
    {
        builder.SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                //.AddJsonFile("Certificados.json", optional: false, reloadOnChange: true)
                .AddEnvironmentVariables();
    }
}
