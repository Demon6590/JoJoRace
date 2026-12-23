using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace JoJoRace.Domain.Models;

public class StandStats
{
    [BsonElement("destructive_power")] public string DestructivePower { get; set; } = "E";
    [BsonElement("speed")] public string Speed { get; set; } = "E";
    [BsonElement("range")] public string Range { get; set; } = "E";
    [BsonElement("stamina")] public string Stamina { get; set; } = "E";
    [BsonElement("precision")] public string Precision { get; set; } = "E";
    [BsonElement("development_potential")] public string DevelopmentPotential { get; set; } = "E";
}

public class Stand
{
    [BsonId, BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = null!;

    [BsonElement("name")] public string Name { get; set; } = null!;
    [BsonElement("description")] public string Description { get; set; } = null!;
    [BsonElement("ability")] public string Ability { get; set; } = null!;
    [BsonElement("stats")] public StandStats Stats { get; set; } = new();
}