using Microsoft.EntityFrameworkCore;
using RailpenTest.Models;

namespace RailpenTest.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Fund> Funds => Set<Fund>();
    public DbSet<MemberFundAssignment> MemberFundAssignments => Set<MemberFundAssignment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Fund>()
            .Property(f => f.PricePerUnit)
            .HasPrecision(18, 4);

        modelBuilder.Entity<MemberFundAssignment>()
            .Property(a => a.Units)
            .HasPrecision(18, 4);
    }
}
