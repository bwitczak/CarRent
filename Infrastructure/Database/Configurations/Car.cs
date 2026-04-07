using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CarRent.Domain.Entities;

namespace CarRent.Infrastructure.Database.Configurations;

public class CarConfiguration : IEntityTypeConfiguration<Car>
{
    public void Configure(EntityTypeBuilder<Car> builder)
    {
        builder.ToTable("Cars");

        builder.Property(x => x.Id)
            .HasColumnName("Id")
            .HasColumnType("uuid")
            .IsRequired();

        builder.Property(x => x.Make)
            .HasColumnName("Make")
            .HasColumnType("varchar(20)")
            .IsRequired();

        builder.Property(x => x.Model)
            .HasColumnName("Model")
            .HasColumnType("varchar(20)")
            .IsRequired();

        builder.Property(x => x.Type)
            .HasColumnName("Type")
            .HasColumnType("car_type")
            .IsRequired();

        builder.HasKey(x => x.Id);
    }
}