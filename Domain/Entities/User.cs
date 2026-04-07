namespace CarRent.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string IDNumber { get; set; }
    public ICollection<Rents> Rents { get; set; } = new List<Rents>();
}