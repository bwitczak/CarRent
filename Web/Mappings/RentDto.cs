using CarRent.Domain.Entities;

namespace CarRent.Web.Mappings;

public class RentDto
{
    public Guid CarId { get; set; }
    public Guid UserId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
}

public static class RentDtoExtensions
{
    public static RentDto ToDto(this Rents rent)
    {
        return new RentDto
        {
            CarId = rent.CarId,
            UserId = rent.UserId,
            StartDate = rent.StartDate,
            EndDate = rent.EndDate,
        };
    }
}