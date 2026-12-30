using BusinessApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BusinessApi.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
        
    }

    public DbSet<Club> Clubs => Set<Club>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
        modelBuilder.Entity<Payment>().HasOne<Club>().WithMany().HasForeignKey(p => p.ClubId);
    }
}