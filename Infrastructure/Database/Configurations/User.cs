using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CarRent.Domain.Entities;

namespace CarRent.Infrastructure.Database.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.Property(x => x.Id)
        .HasColumnName("Id")
        .HasColumnType("uuid")
        .IsRequired();

        builder.Property(x => x.FirstName)
        .HasColumnName("FirstName")
        .HasColumnType("varchar(20)")
        .IsRequired();

        builder.Property(x => x.LastName)
        .HasColumnName("LastName")
        .HasColumnType("varchar(20)")
        .IsRequired();

        builder.Property(x => x.IDNumber)
        .HasColumnName("IDNumber")
        .HasColumnType("varchar(11)")
        .IsRequired();

        builder.HasKey(x => x.Id);
    }
}