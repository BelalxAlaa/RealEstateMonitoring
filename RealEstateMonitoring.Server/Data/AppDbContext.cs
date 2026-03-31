using Microsoft.EntityFrameworkCore;
using RealEstateMonitoring.Server.Models;

namespace RealEstateMonitoring.Server.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // This tells .NET to look for a table named "weather_summaries"
        public DbSet<WeatherSummary> weather_summaries { get; set; }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Project> Projects { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure unique constraint on email address
            modelBuilder.Entity<Client>()
                .HasIndex(c => c.EmailAddress)
                .IsUnique();

            // Configure unique constraint on project name
            modelBuilder.Entity<Project>()
                .HasIndex(p => p.Name)
                .IsUnique();

            // Configure one-to-many relationship
            modelBuilder.Entity<Project>()
                .HasOne(p => p.Client)
                .WithMany(c => c.Projects)
                .HasForeignKey(p => p.ClientId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}