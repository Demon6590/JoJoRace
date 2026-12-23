using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace JoJoRace.Domain.Models;

public class EventEffect
{
    [BsonElement("type")] public string Type { get; set; } = "";
    [BsonElement("targetKey")] public string TargetKey { get; set; } = "";
    [BsonElement("value")] public int Value { get; set; }
}

public class EventChoice
{
    [BsonElement("id")] public int Id { get; set; }
    [BsonElement("text")] public string Text { get; set; } = "";
    [BsonElement("outcomeText")] public string OutcomeText { get; set; } = "";
    [BsonElement("effects")] public List<EventEffect> Effects { get; set; } = new();
}

public class GameEvent
{
    [BsonId, BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = null!;

    [BsonElement("description")] public string Description { get; set; } = "";
    [BsonElement("phase")] public string Phase { get; set; } = "day";
    [BsonElement("choices")] public List<EventChoice> Choices { get; set; } = new();
    [BsonElement("weight")] public int Weight { get; set; } = 1;
}