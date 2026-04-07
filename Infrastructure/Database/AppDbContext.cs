using System.Threading;
using System.Threading.Tasks;
using System.Reflection;
using CarRent.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CarRent.Infrastructure.Database;

public interface IAppDbContext
{
    DbSet<User> Users { get; set; }
    DbSet<Car> Cars { get; set; }
    DbSet<Rents> Rents { get; set; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    public required DbSet<User> Users { get; set; }
    public required DbSet<Car> Cars { get; set; }
    public required DbSet<Rents> Rents { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}