using CarRent.Domain.Entities;
using CarRent.Domain.Factories;
using NUnit.Framework;

namespace CarRent.Tests;

public class CarFactoryTests
{
    [Test]
    public void CreateCar_ShouldPopulateAllProperties()
    {
        var factory = new CarFactory();
        const string make = "Toyota";
        const string model = "Corolla";
        const CarType type = CarType.Sedan;

        var result = factory.CreateCar(make, model, type);

        Assert.That(result.Make, Is.EqualTo(make));
        Assert.That(result.Model, Is.EqualTo(model));
        Assert.That(result.Type, Is.EqualTo(type));
    }
}
