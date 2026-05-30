using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using NeoWatcher.Application.Mapping;
using NeoWatcher.Application.Services;
using NeoWatcher.Domain.Interfaces.Services;

namespace NeoWatcher.Application.DependencyInjection;

public static class DependencyInjection
{
    public static void AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg =>
        {
            cfg.AddProfile<NearEarthObjectMapping>();
        });

        InitServices(services);
    }

    private static void InitServices(this IServiceCollection services)
    {
        services.AddTransient<INearEarthObjectService, NearEarthObjectService>();

        // Важно: все сервисы, которые использует BackgroundService (Singleton), 
        // должны быть Transient
        services.AddTransient<NeoSyncService>();
        services.AddTransient<NasaApiClient>();
        services.AddTransient<NasaDtoMapper>();

        // HttpClient
        services.AddHttpClient<NasaApiClient>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(30);
        });
    }
}