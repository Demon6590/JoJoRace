using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace JoJoRace.Domain.Models;

public class PendingAttack
{
    [BsonElement("attacker_id")] public string AttackerId { get; set; } = "";
    [BsonElement("attacker_name")] public string AttackerName { get; set; } = "";
}

public class GameState
{
    [BsonId, BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = null!;

    [BsonElement("player_id")] public string PlayerId { get; set; } = null!;
    [BsonElement("participant_ids")] public List<string> ParticipantIds { get; set; } = new();
    [BsonElement("day")] public int Day { get; set; } = 1;
    [BsonElement("phase")] public string Phase { get; set; } = "dawn";
    [BsonElement("status")] public string Status { get; set; } = "life";
    [BsonElement("age")] public int Age { get; set; } = 17;
    [BsonElement("invited")] public bool Invited { get; set; }
    [BsonElement("pending_attack")] public PendingAttack? PendingAttack { get; set; }
    [BsonElement("created_at")] public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}