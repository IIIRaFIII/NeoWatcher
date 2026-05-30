using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NeoWatcher.Domain.Entity.NearEarthObject;
using NeoWatcher.Domain.Interfaces.Repositories;
using NeoWatcher.Infrastructure.EFCore.Repositories;

namespace NeoWatcher.Infrastructure.EFCore.DependencyInjection
{
    public static class InfrastructureDependencyInjection
    {
        public static void AddDataAccessLayer(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            services.AddDbContext<ApplicationDbContext>(options =>  
            {
                options.UseNpgsql(connectionString);
                options.UseSnakeCaseNamingConvention();
            });

            services.InitRepositories();
        }
        public static void InitRepositories(this IServiceCollection services)
        {
            services.AddScoped<IBaseRepository<NearEarthObject>, BaseRepository<NearEarthObject>>();
        }
    }
}