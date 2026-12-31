
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TraviBR.Domain.Entities;

namespace TraviBR.Infrastructure.Persistence.Configurations;

public class CompanyUserConfiguration : IEntityTypeConfiguration<CompanyUser>
{
    public void Configure(EntityTypeBuilder<CompanyUser> builder)
    {
        builder.ToTable("CompanyUsers");

        builder.HasKey(cu => cu.IdCompanyUser);

        builder.Property(cu => cu.IdCompanyUser)
            .HasColumnType("uuid")
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(cu => cu.IdUser)
            .HasColumnType("uuid")
            .IsRequired();

        builder.Property(cu => cu.IdCompany)
            .HasColumnType("uuid")
            .IsRequired();

        builder.Property(cu => cu.IdRole)
            .IsRequired();

        // Relación con User.
        builder.HasOne(cu => cu.User)
            .WithMany()
            .HasForeignKey(cu => cu.IdUser)
            .OnDelete(DeleteBehavior.Restrict);

        // Relación con Company.
        builder.HasOne(cu => cu.Company)
            .WithMany()
            .HasForeignKey(cu => cu.IdCompany)
            .OnDelete(DeleteBehavior.Restrict);

        // Relación con Role.
        builder.HasOne(cu => cu.Role)
            .WithMany()
            .HasForeignKey(cu => cu.IdRole)
            .OnDelete(DeleteBehavior.Restrict);

        // Un usuario solo puede pertenecer a una empresa.
        builder.HasIndex(cu => cu.IdUser)
            .IsUnique();

        builder.HasIndex(cu => cu.IdCompany);
        builder.HasIndex(cu => cu.IdRole);
    }
}
