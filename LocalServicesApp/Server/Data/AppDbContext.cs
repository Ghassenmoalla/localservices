using Microsoft.EntityFrameworkCore;
using LocalServicesApp.Shared;

namespace LocalServicesApp.Server.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<LocalServicesApp.Shared.ServiceProvider> ServiceProviders { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed data
        modelBuilder.Entity<LocalServicesApp.Shared.ServiceProvider>().HasData(
            new LocalServicesApp.Shared.ServiceProvider
            {
                Id = 1,
                Name = "John's Plumbing Service",
                Category = "Plumber",
                Phone = "(555) 123-4567",
                Location = "Downtown Area",
                Rating = 4.5
            },
            new LocalServicesApp.Shared.ServiceProvider
            {
                Id = 2,
                Name = "Quick Fix Electric",
                Category = "Electrician",
                Phone = "(555) 987-6543",
                Location = "Westside",
                Rating = 4.8
            },
            new LocalServicesApp.Shared.ServiceProvider
            {
                Id = 3,
                Name = "Green Thumb Landscaping",
                Category = "Landscaper",
                Phone = "(555) 456-7890",
                Location = "North District",
                Rating = 4.2
            }
        );
    }
} 