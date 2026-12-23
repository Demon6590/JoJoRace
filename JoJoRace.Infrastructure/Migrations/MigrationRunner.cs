using JoJoRace.Infrastructure.Mongo;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;

namespace JoJoRace.Infrastructure.Migrations;

public class MigrationRunner
{
    private readonly MongoContext _ctx;
    private readonly IMongoCollection<MigrationRecord> _migrations;
    private readonly IEnumerable<IMigration> _list;
    private readonly ILogger<MigrationRunner> _logger;

    public MigrationRunner(MongoContext ctx, IEnumerable<IMigration> migrations, ILogger<MigrationRunner> logger)
    {
        _ctx = ctx;
        _migrations = ctx.GetCollection<MigrationRecord>("_migrations");
        _list = migrations.OrderBy(m => m.Name);
        _logger = logger;
    }

    public async Task RunAsync()
    {
        var applied = await _migrations.Find(_ => true).Project(m => m.Name).ToListAsync();
        var appliedSet = applied.ToHashSet();

        foreach (var migration in _list)
        {
            if (appliedSet.Contains(migration.Name))
            {
                _logger.LogInformation("Migration {Name} already applied", migration.Name);
                continue;
            }

            _logger.LogInformation("Applying migration {Name}...", migration.Name);
            await migration.UpAsync(_ctx);
            await _migrations.InsertOneAsync(new MigrationRecord { Name = migration.Name });
            _logger.LogInformation("Migration {Name} applied", migration.Name);
        }
    }
}