using Microsoft.Extensions.DependencyInjection;
using MinimalApi.Application.Services;
using MinimalApi.Application.ServicesContracts;

namespace MinimalApi.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAdministratorService, AdministratorService>();
        services.AddScoped<IVehicleService, VehicleService>();

        return services;
    }
}
