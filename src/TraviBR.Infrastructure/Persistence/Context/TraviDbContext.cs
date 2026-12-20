
using Microsoft.EntityFrameworkCore;

namespace TraviBR.Infrastructure.Persistence.Context;

public class TraviDbContext : DbContext
{
    public TraviDbContext(DbContextOptions<TraviDbContext> options)
        : base(options)
    {
    }
}
