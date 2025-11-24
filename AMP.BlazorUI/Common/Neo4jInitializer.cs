using Neo4j.Driver;

namespace AMP.BlazorUI;

public class Neo4jInitializer
{
    // Neo4j driver used to open sessions and run Cypher queries
    private readonly IDriver _driver;

    // The target Neo4j database name (e.g. neo4j, system, custom DB)
    private readonly string _databaseName;

    public Neo4jInitializer(IDriver driver, IConfiguration config)
    {
        _driver = driver;

        // Read database name from configuration, fallback to "neo4j" if missing
        _databaseName = config["Neo4j:Database"] ?? "neo4j";
    }

    public async Task InitializeAsync()
    {
        // Open an asynchronous session against the selected database
        await using var session = _driver.AsyncSession(
            options => options.WithDatabase(_databaseName));

        // List of index creation queries
        // Each one uses "IF NOT EXISTS" to safely avoid duplicate creation
        var indexQueries = new[]
        {
            "CREATE INDEX client_id_idx IF NOT EXISTS FOR (c:Client) ON (c.id);",
            "CREATE INDEX process_guid_idx IF NOT EXISTS FOR (p:Process) ON (p.guid);",
            "CREATE INDEX file_path_idx IF NOT EXISTS FOR (f:File) ON (f.path);",
            "CREATE INDEX filecreated_id_idx IF NOT EXISTS FOR (e:FileCreated) ON (e.id);"
        };

        // Execute all index creation queries in a single write transaction
        await session.ExecuteWriteAsync(async tx =>
        {
            foreach (var query in indexQueries)
            {
                // Run each Cypher query inside the same transaction
                await tx.RunAsync(query);
            }
        });
    }
}

