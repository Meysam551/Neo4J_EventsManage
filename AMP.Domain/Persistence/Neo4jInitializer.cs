
using Neo4j.Driver;

namespace AMP.Domain.Persistence;

public class Neo4jInitializer
{
    private readonly IDriver _driver;
    private readonly string _databaseName;

    public Neo4jInitializer(IDriver driver, string databaseName)
    {
        _driver = driver ?? throw new ArgumentNullException(nameof(driver));
        _databaseName = !string.IsNullOrWhiteSpace(databaseName)
            ? databaseName
            : throw new ArgumentNullException(nameof(databaseName));
    }

    public async Task InitializeAsync()
    {
        // Always use the "system" database for administrative commands
        await using var session = _driver.AsyncSession(o => o.WithDatabase("system"));

        try
        {
            // Get list of all databases
            var result = await session.RunAsync("SHOW DATABASES;");
            var databases = await result.ToListAsync(r => r["name"].As<string>());

            // Create if missing
            if (!databases.Contains(_databaseName))
            {
                Console.WriteLine($"[Neo4j] Creating database '{_databaseName}'...");
                await session.RunAsync($"CREATE DATABASE `{_databaseName}` WAIT;");
                Console.WriteLine($"[Neo4j] Database '{_databaseName}' created successfully.");
            }
            else
            {
                Console.WriteLine($"[Neo4j] Database '{_databaseName}' already exists.");
            }
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[Neo4j] Database initialization failed: {ex.Message}");
            Console.ResetColor();
            throw; // rethrow to log or handle upstream
        }
    }
}
