namespace CarRent.Domain.Entities;

public class Rents
{
    public Guid Id { get; set; }
    public Guid CarId { get; set; }
    public Guid UserId { get; set; }
    public Car Car { get; set; } = null!;
    public User User { get; set; } = null!;
    public required DateOnly StartDate { get; set; }
    public required DateOnly EndDate { get; set; }
}