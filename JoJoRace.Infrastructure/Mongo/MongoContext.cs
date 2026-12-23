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

    public IMongoCollection<Stand> Stands => _db.GetCollection<Stand>("stands");
    public IMongoCollection<GameEvent> Events => _db.GetCollection<GameEvent>("events");
    public IMongoCollection<PoolItem> Names => _db.GetCollection<PoolItem>("names");
    public IMongoCollection<PoolItem> Motivations => _db.GetCollection<PoolItem>("motivations");
    public IMongoCollection<PoolItem> BirthPlaces => _db.GetCollection<PoolItem>("birthplaces");
    public IMongoCollection<Wish> Wishes => _db.GetCollection<Wish>("wishes");
    public IMongoCollection<Character> Characters => _db.GetCollection<Character>("characters");
    public IMongoCollection<GameState> Games => _db.GetCollection<GameState>("games");

    public IMongoCollection<T> GetCollection<T>(string name) => _db.GetCollection<T>(name);
}