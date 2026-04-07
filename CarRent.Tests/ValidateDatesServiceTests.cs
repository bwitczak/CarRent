using CarRent.Domain.Entities;
using CarRent.Services;
using NUnit.Framework;

namespace CarRent.Tests;

public class ValidateDatesServiceTests
{
    private static readonly ValidateDatesService Service = new();

    [Test]
    public void IsValid_ShouldReturnTrue_WhenStartDateIsBeforeEndDate()
    {
        var result = Service.IsValid(new DateOnly(2026, 4, 10), new DateOnly(2026, 4, 15));

        Assert.That(result, Is.True);
    }

    [Test]
    public void IsValid_ShouldReturnTrue_WhenStartDateEqualsEndDate()
    {
        var date = new DateOnly(2026, 4, 10);

        var result = Service.IsValid(date, date);

        Assert.That(result, Is.True);
    }

    [Test]
    public void IsValid_ShouldThrowInvalidDateRangeException_WhenStartDateIsAfterEndDate()
    {
        var startDate = new DateOnly(2026, 4, 11);
        var endDate = new DateOnly(2026, 4, 10);

        var exception = Assert.Throws<InvalidDateRangeException>(() => Service.IsValid(startDate, endDate));

        Assert.Multiple(() =>
        {
            Assert.That(exception, Is.Not.Null);
            Assert.That(exception!.StartDate, Is.EqualTo(startDate));
            Assert.That(exception.EndDate, Is.EqualTo(endDate));
        });
    }

    [Test]
    public void CanCarBeRented_ShouldReturnTrue_WhenThereAreNoExistingRents()
    {
        var rents = new List<Rents>();

        var result = Service.CanCarBeRented(rents, new DateOnly(2026, 4, 10), new DateOnly(2026, 4, 12));

        Assert.That(result, Is.True);
    }

    [Test]
    public void CanCarBeRented_ShouldReturnTrue_WhenRequestedRangeDoesNotOverlap()
    {
        var rents = new List<Rents>
        {
            new() { StartDate = new DateOnly(2026, 4, 1), EndDate = new DateOnly(2026, 4, 5) },
            new() { StartDate = new DateOnly(2026, 4, 12), EndDate = new DateOnly(2026, 4, 15) }
        };

        var result = Service.CanCarBeRented(rents, new DateOnly(2026, 4, 6), new DateOnly(2026, 4, 11));

        Assert.That(result, Is.True);
    }

    [Test]
    public void CanCarBeRented_ShouldReturnTrue_WhenRequestedRangeIsBetweenYearlyBoundary()
    {
        var result = Service.CanCarBeRented(new List<Rents>(), new DateOnly(2025, 12, 31), new DateOnly(2026, 1, 1));

        Assert.That(result, Is.True);
    }

    [Test]
    public void CanCarBeRented_ShouldReturnFalse_WhenRequestedRangeOverlapsExistingRent()
    {
        var rents = new List<Rents>
        {
            new() { StartDate = new DateOnly(2026, 4, 10), EndDate = new DateOnly(2026, 4, 12) }
        };

        var result = Service.CanCarBeRented(rents, new DateOnly(2026, 4, 11), new DateOnly(2026, 4, 15));

        Assert.That(result, Is.False);
    }

    [Test]
    public void CanCarBeRented_ShouldReturnFalse_WhenRequestedRangeTouchesBoundary()
    {
        var rents = new List<Rents>
        {
            new() { StartDate = new DateOnly(2026, 4, 10), EndDate = new DateOnly(2026, 4, 12) }
        };

        var result = Service.CanCarBeRented(rents, new DateOnly(2026, 4, 12), new DateOnly(2026, 4, 14));

        Assert.That(result, Is.False);
    }
}
