namespace CarRent.Domain.Entities;

public class Car
{
    public Guid Id { get; set; }
    public required string Make { get; set; }
    public required string Model { get; set; }
    public required CarType Type { get; set; }
    public ICollection<Rents> Rents { get; set; } = new List<Rents>();
}

public enum CarType
{
    Sedan,
    SUV,
    Van
}