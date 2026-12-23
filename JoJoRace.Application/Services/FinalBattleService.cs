using JoJoRace.Domain.Models;
using JoJoRace.Infrastructure.Mongo;
using MongoDB.Driver;

namespace JoJoRace.Application.Services;

public class FinalBattleResult
{
    public string? WinnerId { get; set; }
    public string? ByeId { get; set; }
}

public class FinalBattleService
{
    private readonly MongoContext _ctx;
    private readonly GameEngine _engine;

    public FinalBattleService(MongoContext ctx, GameEngine engine)
    {
        _ctx = ctx;
        _engine = engine;
    }

    public async Task<FinalBattleResult> RunFinalAsync(string gameId)
    {
        var game = await _ctx.Games.Find(g => g.Id == gameId).FirstAsync();
        var alive = await _ctx.Characters
            .Find(c => game.ParticipantIds.Contains(c.Id) && c.IsAlive)
            .ToListAsync();

        if (alive.Count <= 1)
            return new FinalBattleResult { WinnerId = alive.FirstOrDefault()?.Id };

        string? byeId = null;
        if (alive.Count % 2 == 1)
        {
            var bye = alive[Random.Shared.Next(alive.Count)];
            byeId = bye.Id;
            alive.Remove(bye);
        }

        Shuffle(alive);
        var winners = new List<Character>();
        if (byeId != null)
            winners.Add(await _ctx.Characters.Find(c => c.Id == byeId).FirstAsync());

        for (int i = 0; i < alive.Count; i += 2)
        {
            var winner = await _engine.ResolveDuelAsync(alive[i], alive[i + 1]);
            winners.Add(winner);
        }

        if (winners.Count > 1)
        {
            await PersistAliveAsync(game, winners.Select(w => w.Id).ToList());
            return await RunFinalAsync(gameId);
        }

        return new FinalBattleResult { WinnerId = winners[0].Id, ByeId = byeId };
    }

    private static void Shuffle<T>(IList<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Shared.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    private async Task PersistAliveAsync(GameState game, List<string> aliveIds)
    {
        var all = await _ctx.Characters
            .Find(c => game.ParticipantIds.Contains(c.Id))
            .ToListAsync();
        foreach (var c in all)
        {
            c.IsAlive = aliveIds.Contains(c.Id);
            await _ctx.Characters.ReplaceOneAsync(x => x.Id == c.Id, c);
        }
    }
}