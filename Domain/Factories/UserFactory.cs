using CarRent.Domain.Entities;

namespace CarRent.Domain.Factories;

public interface IUserFactory
{
    User CreateUser(string firstName, string lastName, string idNumber);
}

public class UserFactory : IUserFactory
{
    public User CreateUser(string firstName, string lastName, string idNumber)
    {
        return new User { FirstName = firstName, LastName = lastName, IDNumber = idNumber };
    }
}