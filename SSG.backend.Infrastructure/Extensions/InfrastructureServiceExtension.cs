using SSG.backend.Application.Interfaces;
using SSG.backend.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace SSG.backend.Infrastructure.Extensions
{
    public static class InfrastructureServiceExtension
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            return services;
        }
    }
}
