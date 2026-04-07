using CarRent.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarRent.Infrastructure.Database.Configurations;

public class RentsConfiguration : IEntityTypeConfiguration<Rents>
{
    public void Configure(EntityTypeBuilder<Rents> builder)
    {
        builder.ToTable("Rents");

        builder.Property(x => x.Id)
            .HasColumnName("Id")
            .HasColumnType("uuid")
            .IsRequired();

        builder.Property(x => x.CarId)
            .HasColumnName("CarId")
            .HasColumnType("uuid")
            .IsRequired();

        builder.Property(x => x.UserId)
            .HasColumnName("UserId")
            .HasColumnType("uuid")
            .IsRequired();

        builder.Property(x => x.StartDate)
            .HasColumnName("StartDate")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.EndDate)
            .HasColumnName("EndDate")
            .HasColumnType("date")
            .IsRequired();

        builder.HasKey(x => x.Id);

        builder.HasOne(x => x.Car)
            .WithMany(c => c.Rents)
            .HasForeignKey(x => x.CarId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasOne(x => x.User)
            .WithMany(u => u.Rents)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasIndex(x => x.CarId);
        builder.HasIndex(x => x.UserId);
    }
}
