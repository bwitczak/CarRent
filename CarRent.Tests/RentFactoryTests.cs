using CarRent.Domain.Factories;
using NUnit.Framework;

namespace CarRent.Tests;

public class RentFactoryTests
{
    [Test]
    public void CreateRent_ShouldPopulateAllProperties()
    {
        var factory = new RentFactory();
        var carId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var startDate = new DateOnly(2026, 4, 10);
        var endDate = new DateOnly(2026, 4, 14);

        var result = factory.CreateRent(carId, userId, startDate, endDate);

        Assert.That(result.CarId, Is.EqualTo(carId));
        Assert.That(result.UserId, Is.EqualTo(userId));
        Assert.That(result.StartDate, Is.EqualTo(startDate));
        Assert.That(result.EndDate, Is.EqualTo(endDate));
    }
}
