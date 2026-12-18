using CargoHub.Models.Auth;

namespace CargoHub.Seeder;

using Data;
using Models.Auth;

public static class TestSeeder
{
    public static async Task SeedAsync(AppDbContext db, string apiKey)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new ArgumentException("Test API key cannot be empty.", nameof(apiKey));

        // Create the test user if it does not already exist.
        var userExists = await db.Set<User>()
            .AnyAsync(u => u.ApiKey == apiKey);

        if (userExists)
            return;

        await using var transaction = await db.Database.BeginTransactionAsync();

        var endpointNames = new[] { "clients", "suppliers" };

        var endpoints = new List<ApiEnd>();

        foreach (var name in endpointNames)
        {
            var endpoint = await db.Set<ApiEnd>()
                .FirstOrDefaultAsync(e => e.Name == name);

            if (endpoint == null)
            {
                endpoint = new ApiEnd { Name = name };
                db.Add(endpoint);
                await db.SaveChangesAsync();
            }

            endpoints.Add(endpoint);
        }

        db.Add(new User
        {
            ApiKey = apiKey,
            App = "integration_tests"
        });

        foreach (var endpoint in endpoints)
        {
            db.Add(new Access
            {
                UserId = apiKey,
                ApiEndId = endpoint.Id,
                CanGet = true,
                CanPost = true,
                CanPut = false,
                CanDelete = false
            });
        }

        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}
