using JoJoRace.Domain.Models;
using JoJoRace.Infrastructure.Mongo;
using MongoDB.Driver;

namespace JoJoRace.Application.Services;

public class CharacterFactory
{
    private readonly MongoContext _ctx;

    public CharacterFactory(MongoContext ctx) => _ctx = ctx;

    public async Task<Character> CreatePlayerAsync(string name, string gender, string birthPlace)
    {
        var race = Random.Shared.Next(2) == 0 ? RaceType.Human : RaceType.Vampire;
        var motivation = await RandomPoolValueAsync(_ctx.Motivations);

        var c = new Character
        {
            Name = name,
            Gender = gender,
            BirthPlace = birthPlace,
            Race = race,
            Motivation = motivation,
            IsPlayer = true
        };
        await _ctx.Characters.InsertOneAsync(c);
        return c;
    }

    public async Task<Character> CreateNpcAsync()
    {
        var name = await RandomPoolValueAsync(_ctx.Names);
        var motivation = await RandomPoolValueAsync(_ctx.Motivations);
        var place = await RandomPoolValueAsync(_ctx.BirthPlaces);
        var race = Random.Shared.Next(2) == 0 ? RaceType.Human : RaceType.Vampire;

        var c = new Character
        {
            Name = name,
            BirthPlace = place,
            Race = race,
            Motivation = motivation,
            IsPlayer = false
        };
        await _ctx.Characters.InsertOneAsync(c);
        return c;
    }

    private static async Task<string> RandomPoolValueAsync(IMongoCollection<PoolItem> col)
    {
        var item = await col.Aggregate().Sample(1).FirstOrDefaultAsync();
        return item?.Value ?? "Неизвестно";
    }
}