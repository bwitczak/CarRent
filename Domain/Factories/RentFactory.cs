using CarRent.Domain.Entities;

namespace CarRent.Domain.Factories;

public interface IRentFactory
{
    Rents CreateRent(Guid carId, Guid userId, DateOnly startDate, DateOnly endDate);
}

public class RentFactory : IRentFactory
{
    public Rents CreateRent(Guid carId, Guid userId, DateOnly startDate, DateOnly endDate)
    {
        return new Rents { CarId = carId, UserId = userId, StartDate = startDate, EndDate = endDate };
    }
}