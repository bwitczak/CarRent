using CarRent.Domain.Factories;

namespace CarRent.Domain;

public static class DependencyInjection
{
    public static IServiceCollection AddFactories(this IServiceCollection services)
    {
        services.AddScoped<ICarFactory, CarFactory>();
        services.AddScoped<IRentFactory, RentFactory>();
        services.AddScoped<IUserFactory, UserFactory>();

        return services;
    }
}