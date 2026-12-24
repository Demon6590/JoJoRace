using JoJoRace.Domain.Models;
using JoJoRace.Infrastructure.Mongo;
using MongoDB.Driver;

namespace JoJoRace.Application.Services;

public class WishService
{
    private readonly MongoContext _ctx;
    public WishService(MongoContext ctx) => _ctx = ctx;

    public Task<List<Wish>> GetAllAsync() => _ctx.Wishes.Find(_ => true).ToListAsync();

    public async Task<Character> SetWishAsync(string characterId, string? wishId, string? customText)
    {
        var c = await _ctx.Characters.Find(x => x.Id == characterId).FirstAsync();

        if (!string.IsNullOrWhiteSpace(customText))
            c.Wish = customText;
        else if (wishId != null)
        {
            var w = await _ctx.Wishes.Find(x => x.Id == wishId).FirstOrDefaultAsync();
            c.Wish = w?.Text ?? "Желание не найдено";
        }

        await _ctx.Characters.ReplaceOneAsync(x => x.Id == c.Id, c);
        return c;
    }
}