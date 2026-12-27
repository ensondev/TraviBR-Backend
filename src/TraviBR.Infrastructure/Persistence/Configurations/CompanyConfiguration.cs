
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TraviBR.Domain.Entities;

namespace TraviBR.Infrastructure.Persistence.Configurations;

public class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.ToTable("Companies", table =>
        {
            table.HasCheckConstraint(
                "CK_Companies_Status",
                "\"Status\" IN ('Pending', 'Approved', 'Rejected')"
            );
        });

        builder.HasKey(c => c.IdCompany);

        builder.Property(c => c.IdCompany)
            .HasColumnType("uuid")
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(c => c.CreatedByUserId)
            .HasColumnType("uuid")
            .IsRequired();

        builder.Property(c => c.ParentCompanyId)
            .HasColumnType("uuid")
            .IsRequired(false);

        builder.Property(c => c.CompanyName)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(c => c.TaxId)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(c => c.Country)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(c => c.City)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(c => c.Address)
            .HasMaxLength(250)
            .IsRequired();

        builder.Property(c => c.Description)
            .HasColumnType("text")
            .IsRequired(false);

        builder.Property(c => c.Status)
            .HasMaxLength(20)
            .IsRequired()
            .HasDefaultValue("Pending");

        // Usuario que creó la empresa.
        builder.HasOne(c => c.CreatedByUser)
            .WithMany()
            .HasForeignKey(c => c.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relación jerárquica: empresa principal y franquicias.
        builder.HasOne(c => c.ParentCompany)
            .WithMany(c => c.Franchises)
            .HasForeignKey(c => c.ParentCompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(c => c.CreatedByUserId);

        builder.HasIndex(c => c.ParentCompanyId);
    }
}
