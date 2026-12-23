using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace JoJoRace.Domain.Models;

public class PoolItem
{
    [BsonId, BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = null!;

    [BsonElement("value")] public string Value { get; set; } = "";
    [BsonElement("weight")] public int Weight { get; set; } = 1;
}