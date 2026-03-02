using Microsoft.EntityFrameworkCore;
using RealEstateMonitoring.Server.Models;

namespace RealEstateMonitoring.Server.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // This tells .NET to look for a table named "weather_summaries"
        public DbSet<WeatherSummary> weather_summaries { get; set; }
    }
}