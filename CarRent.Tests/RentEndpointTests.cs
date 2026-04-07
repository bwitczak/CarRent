using System.Net;
using System.Net.Http.Json;
using CarRent.Domain.Entities;
using CarRent.Infrastructure.Database;
using CarRent.Web.Mappings;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace CarRent.Tests;

public class RentEndpointTests
{
    [Test]
    public async Task PostRent_ShouldReturnBadRequest_WhenDatesAreInvalid()
    {
        using var factory = new TestingWebApplicationFactory();
        using var client = factory.CreateClient();

        var request = new RentDto
        {
            CarId = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            StartDate = new DateOnly(2026, 4, 10),
            EndDate = new DateOnly(2026, 4, 9)
        };

        var response = await client.PostAsJsonAsync("/rent", request);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(await response.Content.ReadAsStringAsync(), Is.EqualTo("\"Invalid dates\""));
    }

    [Test]
    public async Task PostRent_ShouldCreateRent_WhenCarIsAvailable()
    {
        using var factory = new TestingWebApplicationFactory();
        using var client = factory.CreateClient();

        var carId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        await SeedCarAndUserAsync(factory.Services, carId, userId);

        var request = new RentDto
        {
            CarId = carId,
            UserId = userId,
            StartDate = new DateOnly(2026, 4, 10),
            EndDate = new DateOnly(2026, 4, 12)
        };

        var response = await client.PostAsJsonAsync("/rent", request);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        var body = await response.Content.ReadFromJsonAsync<RentDto>();
        Assert.That(body, Is.Not.Null);
        Assert.That(body!.CarId, Is.EqualTo(request.CarId));
        Assert.That(body.UserId, Is.EqualTo(request.UserId));
        Assert.That(body.StartDate, Is.EqualTo(request.StartDate));
        Assert.That(body.EndDate, Is.EqualTo(request.EndDate));
    }

    [Test]
    public async Task PostRent_ShouldReturnBadRequest_WhenCarIsNotAvailable()
    {
        using var factory = new TestingWebApplicationFactory();
        using var client = factory.CreateClient();

        var carId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        await SeedCarAndUserAsync(factory.Services, carId, userId);

        await SeedExistingRentAsync(factory.Services, new Rents
        {
            CarId = carId,
            UserId = userId,
            StartDate = new DateOnly(2026, 4, 10),
            EndDate = new DateOnly(2026, 4, 12)
        });

        var request = new RentDto
        {
            CarId = carId,
            UserId = userId,
            StartDate = new DateOnly(2026, 4, 12),
            EndDate = new DateOnly(2026, 4, 13)
        };

        var response = await client.PostAsJsonAsync("/rent", request);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(await response.Content.ReadAsStringAsync(), Is.EqualTo("\"Car is not available\""));
    }

    private static async Task SeedCarAndUserAsync(IServiceProvider services, Guid carId, Guid userId)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        db.Cars.Add(new Car
        {
            Id = carId,
            Make = "Test",
            Model = "Car",
            Type = CarType.Sedan
        });

        db.Users.Add(new User
        {
            Id = userId,
            FirstName = "Test",
            LastName = "User",
            IDNumber = "ID123456789"
        });

        await db.SaveChangesAsync();
    }

    private static async Task SeedExistingRentAsync(IServiceProvider services, Rents rent)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        db.Rents.Add(rent);
        await db.SaveChangesAsync();
    }
}

