using Microsoft.AspNetCore.Mvc;
using RealEstateMonitoring.Server.Data; // Import your DB Context

namespace RealEstateMonitoring.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly AppDbContext _context;

        // This is Dependency Injection. It passes your database into the controller.
        public WeatherForecastController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            // 1. Grab all the summary names from the PostgreSQL database and turn them into an array!
            var dbSummaries = _context.weather_summaries.Select(s => s.Name).ToArray();

            // 2. Generate the forecast using the data from the DB
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),

                // Pick a random summary from your newly fetched database array
                Summary = dbSummaries[Random.Shared.Next(dbSummaries.Length)]
            })
            .ToArray();
        }
    }
}