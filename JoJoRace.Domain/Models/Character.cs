using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace JoJoRace.Domain.Models;

public enum RaceType { Human = 0, Vampire = 1 }

public class CharacterStats
{
    [BsonElement("health")] public int Health { get; set; } = 100;
    [BsonElement("max_health")] public int MaxHealth { get; set; } = 100;
    [BsonElement("stamina")] public int Stamina { get; set; } = 100;
    [BsonElement("max_stamina")] public int MaxStamina { get; set; } = 100;
    [BsonElement("strength")] public int Strength { get; set; } = 10;
    [BsonElement("speed")] public int Speed { get; set; } = 10;
    [BsonElement("has_hamon")] public bool HasHamon { get; set; }
    
}

public class Character
{
    [BsonId, BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = null!;
    
    [BsonElement("age")] public int Age { get; set; } = 0;
    
    [BsonElement("stage")] public string Stage { get; set; } = "childhood"; 

    [BsonElement("name")] public string Name { get; set; } = null!;
    [BsonElement("gender")] public string Gender { get; set; } = "male";
    [BsonElement("birth_place")] public string BirthPlace { get; set; } = "";
    [BsonElement("race")] public RaceType Race { get; set; }
    [BsonElement("motivation")] public string Motivation { get; set; } = "";
    [BsonElement("stats")] public CharacterStats Stats { get; set; } = new();

    [BsonElement("stand_id")] public string? StandId { get; set; }
    [BsonElement("stand_awakened")] public bool StandAwakened { get; set; }
    [BsonElement("is_player")] public bool IsPlayer { get; set; }
    [BsonElement("is_alive")] public bool IsAlive { get; set; } = true;
    [BsonElement("vampire_revealed")] public bool VampireRevealed { get; set; }
    [BsonElement("wish")] public string? Wish { get; set; }
    [BsonElement("progress")] public int Progress { get; set; }
    [BsonElement("rest_bonus")] public bool RestBonus { get; set; }
    [BsonElement("caution")] public int Caution { get; set; }
    [BsonElement("alert")] public int Alert { get; set; }

    [BsonElement("stand_pending")] public bool StandPending { get; set; }
    [BsonElement("hamon_learn")] public bool HamonLearn { get; set; }




}