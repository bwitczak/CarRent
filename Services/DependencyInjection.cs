namespace CarRent.Services;

public static class DependencyInjection
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IValidateDatesService, ValidateDatesService>();

        return services;
    }
}