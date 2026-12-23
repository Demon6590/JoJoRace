using JoJoRace.Domain.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace JoJoRace.Infrastructure.Mongo;

public class MongoContext
{
    private readonly IMongoDatabase _db;

    public MongoContext(IOptions<MongoSettings> opt)
    {
        var client = new MongoClient(opt.Value.ConnectionString);
        _db = client.GetDatabase(opt.Value.DatabaseName);
    }

    public IMongoDatabase Database => _db;

    public IMongoCollection<Stand> Stands => _db.GetCollection<Stand>("stands");
    public IMongoCollection<GameEvent> EventsChildhood => _db.GetCollection<GameEvent>("events_childhood");
    public IMongoCollection<GameEvent> EventsTeenager => _db.GetCollection<GameEvent>("events_teenager");
    public IMongoCollection<GameEvent> EventsMain => _db.GetCollection<GameEvent>("events_main");
    public IMongoCollection<GameEvent> EventsRacer => _db.GetCollection<GameEvent>("events_racer");
    public IMongoCollection<GameEvent> EventsFinale => _db.GetCollection<GameEvent>("events_finale");

    public IMongoCollection<PoolItem> FirstNames => _db.GetCollection<PoolItem>("first_names");
    public IMongoCollection<PoolItem> LastNames => _db.GetCollection<PoolItem>("last_names");
    public IMongoCollection<PoolItem> Motivations => _db.GetCollection<PoolItem>("motivations");
    public IMongoCollection<Wish> Wishes => _db.GetCollection<Wish>("wish");
    public IMongoCollection<CalmMoment> CalmMoments => _db.GetCollection<CalmMoment>("calm_moments");

    public IMongoCollection<Character> Characters => _db.GetCollection<Character>("characters");
    public IMongoCollection<GameState> Games => _db.GetCollection<GameState>("games");

    public IMongoCollection<T> GetCollection<T>(string name) => _db.GetCollection<T>(name);
}