using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TempoMonitor.Application.Abstractions.Locations;
using TempoMonitor.Infrastructure.Persistence;
using TempoMonitor.Infrastructure.Repositories.Locations;
using Microsoft.AspNetCore.Identity;
using TempoMonitor.Infrastructure.Identity;
using TempoMonitor.Application.Abstractions.Users;

namespace TempoMonitor.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<ILocationRepository, LocationRepository>();
        services.AddScoped<IUserRegistrationService, UserRegistrationService>();

        services.AddDbContext<TempoMonitorDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddIdentityCore<ApplicationUser>(options =>
                 {
                     options.User.RequireUniqueEmail = true;
                     options.Password.RequiredLength = 8;
                 })
                 .AddRoles<IdentityRole<Guid>>()
                 .AddEntityFrameworkStores<TempoMonitorDbContext>();


        return services;
    }
}