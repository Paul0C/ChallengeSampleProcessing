using System.Text.Json.Serialization;
using ProcessamentoDeAmostras.Api.Workers;
using ProcessamentoDeAmostras.Core.Config;
using ProcessamentoDeAmostras.Core.Jobs;
using ProcessamentoDeAmostras.Core.Interface;
using ProcessamentoDeAmostras.Core.Services;
using ProcessamentoDeAmostras.Core.Services.Interfaces;

namespace ProcessamentoDeAmostras.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfraestruturaAnalise(this IServiceCollection services)
    {
        services.AddSingleton<CanalUploadAmostras>();
        services.AddSingleton<ArmazenamentoJobs>();
        services.AddSingleton<DetectorAnomalia>();
        services.AddHostedService<WorkerAnalise>();
        return services;
    }

    public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
    {
        var rabbitSettings = new RabbitMqSettings();
        configuration.GetSection(RabbitMqSettings.SectionName).Bind(rabbitSettings);
        services.AddSingleton(rabbitSettings);

        services.AddSingleton<INotificacaoService, NotificacaoService>();
        services.AddSingleton<IAnaliseService, AnaliseService>();
        return services;
    }

    public static IServiceCollection AddControllersApi(this IServiceCollection services)
    {
        services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(
                    new JsonStringEnumConverter(System.Text.Json.JsonNamingPolicy.CamelCase));
                options.JsonSerializerOptions.PropertyNamingPolicy =
                    System.Text.Json.JsonNamingPolicy.CamelCase;
            });
        return services;
    }

    public static IServiceCollection AddCorsApi(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
                policy.AllowAnyOrigin()
                      .AllowAnyHeader()
                      .AllowAnyMethod());
        });
        return services;
    }
}
