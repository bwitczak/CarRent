using CarRent.Domain.Factories;
using NUnit.Framework;

namespace CarRent.Tests;

public class UserFactoryTests
{
    [Test]
    public void CreateUser_ShouldPopulateAllProperties()
    {
        var factory = new UserFactory();
        const string firstName = "Jan";
        const string lastName = "Kowalski";
        const string idNumber = "ABC123456";

        var result = factory.CreateUser(firstName, lastName, idNumber);

        Assert.That(result.FirstName, Is.EqualTo(firstName));
        Assert.That(result.LastName, Is.EqualTo(lastName));
        Assert.That(result.IDNumber, Is.EqualTo(idNumber));
    }
}
