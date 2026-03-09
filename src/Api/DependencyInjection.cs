using System.Diagnostics.CodeAnalysis;
using Api.Domain.Users;
using Api.SharedKernel;
using Api.Users.Application.Queries;
using Api.Users.Data;
using Microsoft.EntityFrameworkCore;
using DataContext = Api.SharedKernel.Data.DataContext;

namespace Api;

[SuppressMessage("ReSharper", "UnusedParameter.Local")]
public static class DependencyInjection
{
    public static IServiceCollection AddDependencyRegistrations(this IServiceCollection services, IConfiguration configuration)
    {
        ApplicationLayer(services);
        DomainLayer(services);
        DataLayer(services, configuration);
        SharedKernel(services);

        return services;
    }

    private static void SharedKernel(IServiceCollection services) => services.AddSingleton<IDateTimeProvider, DateTimeProvider>();

    private static void DataLayer(IServiceCollection services, IConfiguration configuration)
    {
        // why? Store Connection strings and credentials securely (e.g., secrets, config providers).
        services.AddDbContext<DataContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IUserRepository, UserRepository>();
    }

    private static void ApplicationLayer(IServiceCollection services) => services.AddScoped<IUserQuery, UserQuery>();

    private static void DomainLayer(IServiceCollection _)
    {
    }
}
