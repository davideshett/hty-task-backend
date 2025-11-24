using Auth.Domain.Entities;
using Auth.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Auth.Infrastructure.Seeder;

public class DatabaseSeeder : IDatabaseSeeder
{
    private readonly IHostEnvironment _env;
    private readonly ILogger<DatabaseSeeder> _logger;
    private readonly ApplicationDbContext _database;

    public DatabaseSeeder(IHostEnvironment env, ILogger<DatabaseSeeder> logger, ApplicationDbContext database)
    {
        _env = env;
        _logger = logger;
        _database = database;
    }

    private List<Event> GetEventsAsync()
    {
        var path = Path.Combine(_env.ContentRootPath, "../Auth.Infrastructure/Seeder/Event.json");
        var jsonData = File.ReadAllText(path);
        var list = JsonConvert.DeserializeObject<List<Event>>(jsonData);

        return list;
    }

    public async Task SeedEvents()
    {
        try
        {
            // First, check if we can connect to the database
            if (!await _database.Database.CanConnectAsync())
            {
                _logger.LogError("Cannot connect to database. Please check your connection string.");
                return;
            }

            // Check if events table exists and has data
            var tableExists = await _database.Database.CanConnectAsync();
            if (!tableExists)
            {
                _logger.LogInformation("Events table doesn't exist yet. Will be created during seeding.");
            }
            else
            {
                // Use AnyAsync() instead of ToList().Count for better performance
                var hasData = await _database.Events.AnyAsync();
                if (hasData)
                {
                    _logger.LogInformation("Database already contains data - skipping seeding");
                    return;
                }
            }

            var events = GetEventsAsync();
            foreach (var item in events)
            {
                await _database.Events.AddAsync(new Event
                {
                    Summary = item.Summary,
                    Capacity = item.Capacity,
                    Title = item.Title,
                    Location = item.Location,
                    EventDate = item.EventDate,
                });
                await _database.SaveChangesAsync();
            }

            _logger.LogInformation("Database seeded successfully with {Count} Events", events.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding the database");
            throw; // Optional: rethrow if you want startup to fail
        }
    }
}