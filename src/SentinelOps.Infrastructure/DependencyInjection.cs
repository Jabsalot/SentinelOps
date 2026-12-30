using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SentinelOps.Infrastructure.Persistence;
using SentinelOps.Application.Interfaces;
using SentinelOps.Infrastructure.Persistence.Repositories;

namespace SentinelOps.Infrastructure;

/// <summary>
/// This tells us how infrastructure services are registered with the API.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Allows us to register infrastructure services from another
    /// project, such as the API project, without having to reference
    /// the infrastructure project directly.
    /// </summary>
    /// <param name="services"></param>
    /// <param name="configuration"></param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Retrieves the database connection string from application configuration
        var connectionString =
            configuration.GetConnectionString("SentinelOps")
            ?? throw new InvalidOperationException(
                "Connection string 'SentinelOps' was not configured.");

        // Registers the context with dependency injection and configures it to use PostgreSQL
        services.AddDbContext<SentinelOpsDbContext>(options =>
            options.UseNpgsql(connectionString));

        // Created a scoped service for the security event repository,
        // which allows us to inject it into other services or controllers.
        services.AddScoped<ISecurityEventRepository, SecurityEventRepository>();

        return services;
    }
}