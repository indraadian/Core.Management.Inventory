using Domain.Interfaces;
using Domain.Repositories;
using Infrastructures.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructures;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }
}
