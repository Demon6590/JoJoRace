using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace JoJoRace.Domain.Models;

public class CalmMoment
{
    [BsonId, BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = null!;

    [BsonElement("text")] public string Text { get; set; } = "";
    [BsonElement("phase")] public string Phase { get; set; } = "day";
}