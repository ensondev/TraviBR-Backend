using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TraviBR.Domain.Entities;

namespace TraviBR.Infrastructure.Persistence.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles", table =>
        {
            table.HasCheckConstraint(
                "CK_Roles_Name",
                "\"Name\" IN ('Administrator', 'Advisor', 'Intern')"
            );
        });

        builder.HasKey(r => r.IdRole);

        builder.Property(r => r.IdRole)
            .UseIdentityByDefaultColumn();

        builder.Property(r => r.Name)
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(r => r.Name)
            .IsUnique();

        builder.HasData(
            new Role { IdRole = 2, Name = "Administrator" },
            new Role { IdRole = 3, Name = "Advisor" },
            new Role { IdRole = 4, Name = "Intern" }
        );
    }
}