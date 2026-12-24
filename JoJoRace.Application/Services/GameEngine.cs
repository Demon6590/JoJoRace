using JoJoRace.Domain.Models;
using JoJoRace.Infrastructure.Mongo;
using MongoDB.Driver;

namespace JoJoRace.Application.Services;

public class GameEngine
{
    private readonly MongoContext _ctx;
    private readonly CharacterFactory _factory;
    private readonly BattleEngine _battle = new();

    public GameEngine(MongoContext ctx, CharacterFactory factory)
    {
        _ctx = ctx;
        _factory = factory;
    }

    public async Task<GameState> GetGameAsync(string id) =>
        await _ctx.Games.Find(g => g.Id == id).FirstAsync();

    public async Task<Character> GetCharacterAsync(string id) =>
        await _ctx.Characters.Find(c => c.Id == id).FirstAsync();

    // ── Жизненный цикл 0 → 30 ──
    public async Task<GameState> AdvanceLifeYearAsync(string gameId)
    {
        var game = await GetGameAsync(gameId);
        var player = await GetCharacterAsync(game.PlayerId);

        if (game.Status != "life") return game;

        player.Age++;

        player.Stage = player.Age switch
        {
            < 7  => "childhood",
            < 13 => "child",
            < 18 => "teenager",
            _    => "adult"
        };

        if (player.Age >= 18)
        {
            double chance = player.Age >= 30 ? 1.0 : (player.Age - 17) * 0.08;
            game.Invited = Random.Shared.NextDouble() < chance;
            if (game.Invited) game.Status = "race";
        }

        await _ctx.Characters.ReplaceOneAsync(c => c.Id == player.Id, player);
        await _ctx.Games.ReplaceOneAsync(g => g.Id == game.Id, game);
        return game;
    }

    // ── Старт гонки ──
    public async Task<GameState> StartRaceAsync(string gameId)
    {
        var game = await GetGameAsync(gameId);

        if (game.ParticipantIds.Count == 0)
        {
            var npcs = new List<Character>();
            for (int i = 0; i < 7; i++) npcs.Add(await _factory.CreateNpcAsync());

            game.ParticipantIds = new List<string> { game.PlayerId };
            game.ParticipantIds.AddRange(npcs.Select(n => n.Id));
        }

        game.Day = 1;
        game.Phase = "dawn";
        game.Status = "race";
        game.PendingAttack = null;

        await _ctx.Games.ReplaceOneAsync(g => g.Id == game.Id, game);
        return game;
    }

    // ── Обработка фазы ──
    public async Task<GameState> ProcessPhaseAsync(string gameId)
    {
        var game = await GetGameAsync(gameId);
        var player = await GetCharacterAsync(game.PlayerId);

        if (game.Status != "race")
            return game;

        switch (game.Phase)
        {
            case "dawn":
                player.Stats.Stamina = Math.Min(player.Stats.MaxStamina, player.Stats.Stamina + 20);
                player.Stats.Health = Math.Min(player.Stats.MaxHealth, player.Stats.Health + 10);
                game.Phase = "day";
                break;

            case "day":
                game.Phase = "night";
                break;

            case "night":
            {
                var aliveNpcs = await _ctx.Characters
                    .Find(c => game.ParticipantIds.Contains(c.Id) && c.Id != game.PlayerId && c.IsAlive)
                    .ToListAsync();

                double attackChance = player.VampireRevealed ? 0.55 : 0.35;

                if (aliveNpcs.Count > 0 && Random.Shared.NextDouble() < attackChance)
                {
                    var attacker = aliveNpcs[Random.Shared.Next(aliveNpcs.Count)];
                    game.PendingAttack = new PendingAttack
                    {
                        AttackerId = attacker.Id,
                        AttackerName = attacker.Name
                    };
                    await _ctx.Games.ReplaceOneAsync(g => g.Id == game.Id, game);
                    return game;
                }

                game.Day++;
                game.Phase = "dawn";

                if (game.Day > 80 || await AliveCountAsync(game) <= 1)
                    game.Status = "finished";

                break;
            }
        }
        await _ctx.Characters.ReplaceOneAsync(c => c.Id == player.Id, player);
        await _ctx.Games.ReplaceOneAsync(g => g.Id == game.Id, game);
        return game;
    }

    // ── Случайное событие по стадии ──
    public async Task<GameEvent?> DrawEventAsync(Character player, string phase)
    {
        var filter = Builders<GameEvent>.Filter.Eq(e => e.Phase, phase);

        IMongoCollection<GameEvent> col = player.Stage switch
        {
            "childhood" => _ctx.EventsChildhood,
            "child" => _ctx.EventsTeenager,
            "teenager" => _ctx.EventsTeenager,
            "adult" => _ctx.EventsMain,
            _ => _ctx.EventsRacer
        };

        return await col.Aggregate().Match(filter).Sample(1).FirstOrDefaultAsync();
    }

    public async Task<string> GetCalmMomentAsync(string phase)
    {
        var filter = Builders<CalmMoment>.Filter.Eq(c => c.Phase, phase);
        var moment = await _ctx.CalmMoments.Aggregate().Match(filter).Sample(1).FirstOrDefaultAsync();
        return moment?.Text ?? "Тихий момент. Вы просто дышите.";
    }

    // ── Дуэль ──
    public async Task<Character> ResolveDuelAsync(Character a, Character b)
    {
        var standA = a.StandId == null ? null : await _ctx.Stands.Find(s => s.Id == a.StandId).FirstOrDefaultAsync();
        var standB = b.StandId == null ? null : await _ctx.Stands.Find(s => s.Id == b.StandId).FirstOrDefaultAsync();

        int rounds = 0;
        while (a.IsAlive && b.IsAlive && rounds < 10)
        {
            var actA = (BattleAction)Random.Shared.Next(3);
            var actB = (BattleAction)Random.Shared.Next(3);
            bool useStandA = standA != null && Random.Shared.NextDouble() < 0.4;
            _battle.Resolve(a, b, actA, actB, useStandA, standA, standB);
            rounds++;
        }

        Character winner;
        if (!a.IsAlive) winner = b;
        else if (!b.IsAlive) winner = a;
        else if (a.Stats.Health != b.Stats.Health)
            winner = a.Stats.Health > b.Stats.Health ? a : b;
        else
            winner = Random.Shared.Next(2) == 0 ? a : b;

        await _ctx.Characters.ReplaceOneAsync(c => c.Id == a.Id, a);
        await _ctx.Characters.ReplaceOneAsync(c => c.Id == b.Id, b);
        return winner;
    }

    public async Task<int> AliveCountAsync(GameState game) =>
        (int)await _ctx.Characters.CountDocumentsAsync(c => game.ParticipantIds.Contains(c.Id) && c.IsAlive);
}