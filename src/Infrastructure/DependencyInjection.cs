using Microsoft.Extensions.DependencyInjection;
using MinimalApi.Domain.RepositoriesContract;
using MinimalApi.Infrastructure.Repositories;

namespace MinimalApi.Infrastructure;

public static class DependencyInjection
{

    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IAdministratorRepository, AdministratorRepository>();
        services.AddScoped<IVehicleRepository, VehicleRepository>();

        return services;
    }
}
