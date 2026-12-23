using JoJoRace.Application.Services;
using JoJoRace.Domain.Models;
using JoJoRace.Infrastructure.Mongo;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace JoJoRace.Api.Controllers;

public record NewGameRequest(string Name, string Gender, string BirthPlace);
public record ApplyEventRequest(string EventId, int ChoiceId);
public record SetWishRequest(string? WishId, string? CustomText);

[ApiController]
[Route("api/game")]
public class GameController : ControllerBase
{
    private readonly MongoContext _ctx;
    private readonly GameEngine _engine;
    private readonly CharacterFactory _factory;
    private readonly BattleEngine _battle = new();
    private readonly FinalBattleService _final;
    private readonly WishService _wish;
    private readonly EpilogueService _epilogue;
    private readonly EventApplier _applier = new();

    public GameController(
        MongoContext ctx, GameEngine engine, CharacterFactory factory,
        FinalBattleService final, WishService wish, EpilogueService epilogue)
    {
        _ctx = ctx; _engine = engine; _factory = factory;
        _final = final; _wish = wish; _epilogue = epilogue;
    }

    [HttpPost("new")]
    public async Task<IActionResult> NewGame([FromBody] NewGameRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Name))
            return BadRequest("Имя не может быть пустым");

        var player = await _factory.CreatePlayerAsync(req.Name, req.Gender, req.BirthPlace);
        var game = new GameState { PlayerId = player.Id, Phase = "life", Status = "life" };
        await _ctx.Games.InsertOneAsync(game);
        return Ok(new { gameId = game.Id, playerId = player.Id });
    }

    [HttpGet("{gameId}/state")]
    public async Task<IActionResult> GetState(string gameId)
    {
        var game = await _ctx.Games.Find(g => g.Id == gameId).FirstAsync();
        var player = await _ctx.Characters.Find(c => c.Id == game.PlayerId).FirstAsync();

        string? standName = null;
        if (player.StandId != null)
        {
            var stand = await _ctx.Stands.Find(s => s.Id == player.StandId).FirstOrDefaultAsync();
            standName = stand?.Name;
        }

        return Ok(new
        {
            game,
            player = new
            {
                player.Id, player.Name, player.Race, player.Motivation,
                player.BirthPlace, player.Stats, player.IsAlive,
                player.Progress, player.Age, player.Stage, standName
            }
        });
    }

    [HttpPost("{gameId}/life/advance")]
    public async Task<IActionResult> AdvanceLife(string gameId) =>
        Ok(await _engine.AdvanceLifeYearAsync(gameId));

    [HttpPost("{gameId}/race/start")]
    public async Task<IActionResult> StartRace(string gameId) =>
        Ok(await _engine.StartRaceAsync(gameId));

    [HttpPost("{gameId}/race/phase")]
    public async Task<IActionResult> ProcessPhase(string gameId) =>
        Ok(await _engine.ProcessPhaseAsync(gameId));

    [HttpGet("{gameId}/event/random")]
    public async Task<IActionResult> RandomEvent(string gameId, [FromQuery] string phase = "day")
    {
        var game = await _ctx.Games.Find(g => g.Id == gameId).FirstAsync();
        var player = await _ctx.Characters.Find(c => c.Id == game.PlayerId).FirstAsync();
        return Ok(await _engine.DrawEventAsync(player, phase));
    }

    [HttpPost("{gameId}/event/apply")]
    public async Task<IActionResult> ApplyEvent(string gameId, [FromBody] ApplyEventRequest req)
    {
        var game = await _ctx.Games.Find(g => g.Id == gameId).FirstAsync();
        var player = await _ctx.Characters.Find(c => c.Id == game.PlayerId).FirstAsync();
        var ev = await _ctx.EventsChildhood.Find(e => e.Id == req.EventId).FirstOrDefaultAsync()
              ?? await _ctx.EventsTeenager.Find(e => e.Id == req.EventId).FirstOrDefaultAsync()
              ?? await _ctx.EventsMain.Find(e => e.Id == req.EventId).FirstOrDefaultAsync()
              ?? await _ctx.EventsRacer.Find(e => e.Id == req.EventId).FirstOrDefaultAsync()
              ?? await _ctx.EventsFinale.Find(e => e.Id == req.EventId).FirstOrDefaultAsync();

        var choice = ev?.Choices.FirstOrDefault(c => c.Id == req.ChoiceId);
        if (choice == null) return BadRequest("Выбор не найден");

        _applier.Apply(player, choice);
        await _ctx.Characters.ReplaceOneAsync(c => c.Id == player.Id, player);
        return Ok(new { outcomeText = choice.OutcomeText });
    }

    [HttpPost("battle/round")]
    public async Task<IActionResult> BattleRound([FromBody] BattleRoundRequest req)
    {
        var attacker = await _ctx.Characters.Find(c => c.Id == req.AttackerId).FirstAsync();
        var defender = await _ctx.Characters.Find(c => c.Id == req.DefenderId).FirstAsync();

        if (!defender.IsPlayer)
            req.DefenderAction = (BattleAction)Random.Shared.Next(3);

        var aStand = attacker.StandId == null ? null :
            await _ctx.Stands.Find(s => s.Id == attacker.StandId).FirstOrDefaultAsync();
        var dStand = defender.StandId == null ? null :
            await _ctx.Stands.Find(s => s.Id == defender.StandId).FirstOrDefaultAsync();

        var result = _battle.Resolve(attacker, defender, req.AttackerAction,
            req.DefenderAction, req.UseStand, aStand, dStand);

        await _ctx.Characters.ReplaceOneAsync(c => c.Id == attacker.Id, attacker);
        await _ctx.Characters.ReplaceOneAsync(c => c.Id == defender.Id, defender);
        return Ok(result);
    }

    [HttpPost("{gameId}/battle/resolve")]
    public async Task<IActionResult> ResolvePendingBattle(string gameId)
    {
        var game = await _ctx.Games.Find(g => g.Id == gameId).FirstAsync();
        if (game.PendingAttack == null) return BadRequest("Нет активного нападения");

        var player = await _ctx.Characters.Find(c => c.Id == game.PlayerId).FirstAsync();
        var attacker = await _ctx.Characters.Find(c => c.Id == game.PendingAttack.AttackerId).FirstAsync();

        var winner = await _engine.ResolveDuelAsync(player, attacker);
        game.PendingAttack = null;

        if (winner.Id == player.Id)
        {
            game.Day++;
            game.Phase = "dawn";
        }
        else
        {
            player.IsAlive = false;
            game.Status = "finished";
        }

        await _ctx.Characters.ReplaceOneAsync(c => c.Id == player.Id, player);
        await _ctx.Games.ReplaceOneAsync(g => g.Id == game.Id, game);

        return Ok(new { game, winnerId = winner.Id, playerAlive = player.IsAlive });
    }

    [HttpPost("{gameId}/final")]
    public async Task<IActionResult> RunFinal(string gameId) =>
        Ok(await _final.RunFinalAsync(gameId));

    [HttpGet("wishes")]
    public async Task<IActionResult> GetAllWishes() => Ok(await _wish.GetAllAsync());

    [HttpPost("{gameId}/wish")]
    public async Task<IActionResult> SetWish(string gameId, [FromBody] SetWishRequest req)
    {
        var game = await _ctx.Games.Find(g => g.Id == gameId).FirstAsync();
        var player = await _wish.SetWishAsync(game.PlayerId, req.WishId, req.CustomText);
        return Ok(new { player.Wish });
    }

    [HttpGet("{gameId}/epilogue")]
    public async Task<IActionResult> Epilogue(string gameId) =>
        Ok(await _epilogue.BuildAsync(gameId));

    [HttpGet("{gameId}/calm")]
    public async Task<IActionResult> Calm(string gameId, [FromQuery] string phase = "day")
    {
        var text = await _engine.GetCalmMomentAsync(phase);
        return Ok(new { text });
    }
}