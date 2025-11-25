using CA.ApplicationLayer.Interfaces;
using CA.InfrastructureLayer.Data;
using CA.InfrastructureLayer.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace CA.InfrastructureLayer
{
    public static class DependencyInjection
    {
        // FIX: Corrected method name to AddInfrastructureServices (from previous discussions)
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            // ❌ Remove: services.AddDbContext<AppDbContext>(... options.UseSqlServer(...)

            //  services.AddDbContext<AppDbContext>(options =>
           // options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            // ✅ Register MockDatabase as a Singleton (since it holds in-memory state)
            services.AddSingleton<MockDatabase>();

            // ✅ Register the Generic Repository
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            return services;
        }
    }
}