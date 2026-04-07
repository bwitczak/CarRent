using CarRent.Domain.Entities;

namespace CarRent.Services;

public interface IValidateDatesService
{
    bool IsValid(DateOnly startDate, DateOnly endDate);
    bool CanCarBeRented(List<Rents> rents, DateOnly startDate, DateOnly endDate);
}

public class ValidateDatesService : IValidateDatesService
{
    public bool IsValid(DateOnly startDate, DateOnly endDate)
    {
        if (startDate > endDate)
        {
            throw new InvalidDateRangeException(startDate, endDate);
        }

        return true;
    }
    public bool CanCarBeRented(List<Rents> rents, DateOnly startDate, DateOnly endDate)
    {
        foreach (var rent in rents)
        {
            if (!(rent.EndDate < startDate || rent.StartDate > endDate))
            {
                return false;
            }
        }

        return true;
    }
}

public sealed class InvalidDateRangeException : Exception
{
    public InvalidDateRangeException(DateOnly startDate, DateOnly endDate)
        : base($"Start date '{startDate:yyyy-MM-dd}' cannot be after end date '{endDate:yyyy-MM-dd}'.")
    {
        StartDate = startDate;
        EndDate = endDate;
    }

    public DateOnly StartDate { get; }
    public DateOnly EndDate { get; }
}
