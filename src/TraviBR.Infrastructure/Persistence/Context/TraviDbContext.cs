
using Microsoft.EntityFrameworkCore;
using TraviBR.Domain.Entities;
using TraviBR.Infrastructure.Persistence.Configurations;

namespace TraviBR.Infrastructure.Persistence.Context;

public class TraviDbContext : DbContext
{
    public TraviDbContext(DbContextOptions<TraviDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<Company> Companies => Set<Company>();

    public DbSet<Role> Roles => Set<Role>();

    public DbSet<CompanyUser> CompanyUsers => Set<CompanyUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new CompanyConfiguration());
        modelBuilder.ApplyConfiguration(new RoleConfiguration());
        modelBuilder.ApplyConfiguration(new CompanyUserConfiguration());
    }
}
