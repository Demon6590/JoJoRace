using JoJoRace.Domain.Models;
using JoJoRace.Infrastructure.Mongo;
using MongoDB.Driver;

namespace JoJoRace.Application.Services;

public class EpilogueService
{
    private readonly MongoContext _ctx;
    public EpilogueService(MongoContext ctx) => _ctx = ctx;

    public async Task<EpilogueResult> BuildAsync(string gameId)
    {
        var game = await _ctx.Games.Find(g => g.Id == gameId).FirstAsync();
        var player = await _ctx.Characters.Find(c => c.Id == game.PlayerId).FirstAsync();

        int hp = player.Stats.Health;
        int deathAge;
        string cause;

        if (hp <= 40)      { deathAge = Random.Shared.Next(31, 61); cause = "смерть от старых ран"; }
        else if (hp <= 60) { deathAge = Random.Shared.Next(61, 100); cause = "смерть от инфаркта"; }
        else               { deathAge = Random.Shared.Next(70, 100); cause = "смерть от старости"; }

        var wish = player.Wish ?? "Желание не было загадано";

        return new EpilogueResult
        {
            DeathAge = deathAge,
            Cause = cause,
            Lines = new List<string>
            {
                "Вы победили в «Гонке за желанием».",
                $"Ваше желание: «{wish}».",
                $"Вы прожили до {deathAge} лет. Причина смерти: {cause}."
            }
        };
    }
}