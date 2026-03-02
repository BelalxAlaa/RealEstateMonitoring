using System.ComponentModel.DataAnnotations.Schema; // 1. Add this requirement!

namespace RealEstateMonitoring.Server.Models
{
    [Table("weather_summaries")] // Maps to the exact table name
    public class WeatherSummary
    {
        [Column("id")] // Maps the C# 'Id' to the PostgreSQL 'id'
        public int Id { get; set; }

        [Column("name")] // Maps the C# 'Name' to the PostgreSQL 'name'
        public string Name { get; set; }
    }
}