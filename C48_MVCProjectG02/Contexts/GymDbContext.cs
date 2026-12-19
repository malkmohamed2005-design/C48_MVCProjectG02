using C48_MVCProjectG02.Entities;
using Microsoft.EntityFrameworkCore;

namespace C48_MVCProjectG02.Contexts;

public class GymDbContext : DbContext
{
    public GymDbContext(DbContextOptions<GymDbContext> options) : base(options) { }

    public DbSet<Plan> Plans { get; set; }
    public DbSet<Membership> Memberships { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Plan>().Property(p => p.Price).HasPrecision(18, 2);
    }
}
