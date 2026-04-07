using Bogus;
using CarRent.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CarRent.Infrastructure.Database;

public static class DbSeeder
{
    private const int UserCount = 5;
    private const int RentCount = 12;

    public static async Task<bool> IsSeededAsync(AppDbContext context, CancellationToken cancellationToken = default)
    {
        var hasUsers = await context.Users.AnyAsync(cancellationToken);
        var hasCars = await context.Cars.AnyAsync(cancellationToken);
        var hasRents = await context.Rents.AnyAsync(cancellationToken);

        return hasUsers && hasCars && hasRents;
    }

    public static async Task SeedAsync(AppDbContext context, CancellationToken cancellationToken = default)
    {
        if (await IsSeededAsync(context, cancellationToken))
            return;

        var users = new Faker<User>("pl")
            .RuleFor(u => u.Id, f => f.Random.Guid())
            .RuleFor(u => u.FirstName, f => Truncate(f.Name.FirstName(), 20))
            .RuleFor(u => u.LastName, f => Truncate(f.Name.LastName(), 20))
            .RuleFor(u => u.IDNumber, f => f.Random.Replace("###########"))
            .Generate(UserCount);

        var carFaker = new Faker();
        var cars = Enum.GetValues<CarType>()
            .Select(type => new Car
            {
                Id = carFaker.Random.Guid(),
                Make = Truncate(carFaker.Vehicle.Manufacturer(), 20),
                Model = Truncate(carFaker.Vehicle.Model(), 20),
                Type = type
            })
            .ToList();

        var userIds = users.Select(u => u.Id).ToList();
        var carIds = cars.Select(c => c.Id).ToList();

        var rents = new Faker<Rents>()
            .CustomInstantiator(f =>
            {
                var start = DateOnly.FromDateTime(f.Date.Between(
                    DateTime.UtcNow.Date.AddMonths(-3),
                    DateTime.UtcNow.Date.AddMonths(2)));
                var end = start.AddDays(f.Random.Int(1, 21));
                return new Rents
                {
                    Id = f.Random.Guid(),
                    CarId = f.PickRandom(carIds),
                    UserId = f.PickRandom(userIds),
                    StartDate = start,
                    EndDate = end,
                };
            })
            .Generate(RentCount);

        await context.Users.AddRangeAsync(users, cancellationToken);
        await context.Cars.AddRangeAsync(cars, cancellationToken);
        await context.Rents.AddRangeAsync(rents, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    private static string Truncate(string value, int maxLength) =>
        value.Length <= maxLength ? value : value[..maxLength];
}
