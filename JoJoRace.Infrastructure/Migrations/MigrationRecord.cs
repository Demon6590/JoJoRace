
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace JoJoRace.Infrastructure.Migrations;

public class MigrationRecord
{
    [BsonId, BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = null!;

    [BsonElement("name")] public string Name { get; set; } = null!;
    [BsonElement("applied_at")] public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
}