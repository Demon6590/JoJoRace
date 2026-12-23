using JoJoRace.Infrastructure.Mongo;

namespace JoJoRace.Infrastructure.Migrations;

public interface IMigration
{
    string Name { get; }
    Task UpAsync(MongoContext ctx);
}