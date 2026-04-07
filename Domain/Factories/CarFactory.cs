using CarRent.Domain.Entities;

namespace CarRent.Domain.Factories;

public interface ICarFactory
{
    Car CreateCar(string make, string model, CarType type);
}

public class CarFactory : ICarFactory
{
    public Car CreateCar(string make, string model, CarType type)
    {
        return new Car { Make = make, Model = model, Type = type };
    }
}