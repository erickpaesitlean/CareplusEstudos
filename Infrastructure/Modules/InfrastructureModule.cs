using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Domain.Interfaces;
using Infrastructure.Repositories;
using Application.Services.Interfaces;
using Application.Services;
using Infrastructure.Data;

namespace Infrastructure.Modules
{
    public static class InfrastructureModule
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            AddDatabaseContext(services, configuration);
            AddRepositories(services);
            AddServices(services);
            return services;
        }

        internal static IServiceCollection AddDatabaseContext(IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseOracle(configuration.GetConnectionString("OracleConnection")));
            return services;
        }

        internal static IServiceCollection AddRepositories(IServiceCollection services)
        {
            services.AddScoped<IConvenioRepository, ConvenioRepository>();
            return services;
        }

        internal static IServiceCollection AddServices(IServiceCollection services)
        {
            services.AddTransient<IConvenioService, ConvenioService>();
            return services;
        }
    }
}