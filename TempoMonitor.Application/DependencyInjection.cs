using Microsoft.Extensions.DependencyInjection;
using TempoMonitor.Application.UseCases.Locations;
using TempoMonitor.Application.UseCases.Users;

namespace TempoMonitor.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<CreateLocation>();
        services.AddScoped<GetAllLocations>();
        services.AddScoped<GetLocationById>();
        services.AddScoped<DeactivateLocation>();
        services.AddScoped<UpdateLocation>();
        services.AddScoped<RegisterUser>();

        return services;
    }
}