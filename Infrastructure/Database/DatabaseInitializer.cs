using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CarRent.Infrastructure.Database;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var hasPendingMigrations = (await context.Database.GetPendingMigrationsAsync(cancellationToken)).Any();
        if (hasPendingMigrations)
            await context.Database.MigrateAsync(cancellationToken);

        if (await DbSeeder.IsSeededAsync(context, cancellationToken))
            return;

        await DbSeeder.SeedAsync(context, cancellationToken);
    }
}
