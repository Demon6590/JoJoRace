using JoJoRace.Domain.Models;
using JoJoRace.Infrastructure.Mongo;
using MongoDB.Driver;

namespace JoJoRace.Infrastructure.Migrations;

public class M001_SeedStands : IMigration
{
    public string Name => "001_seed_stands";

    public async Task UpAsync(MongoContext ctx)
    {
        if (await ctx.Stands.CountDocumentsAsync(FilterDefinition<Stand>.Empty) > 0) return;

        await ctx.Stands.InsertManyAsync(new[]
        {
            new Stand { Name = "Magician's Red",
                Description = "Гуманоид с птичьей головой, контролирует пламя.",
                Ability = "Пламя, игнорирующее законы физики",
                Stats = new StandStats { DestructivePower="B", Speed="B", Range="C", Stamina="B", Precision="C", DevelopmentPotential="D" } },
            new Stand { Name = "The World",
                Description = "Стенд ближнего боя, останавливает время.",
                Ability = "Остановка времени на несколько секунд",
                Stats = new StandStats { DestructivePower="A", Speed="A", Range="C", Stamina="A", Precision="B", DevelopmentPotential="B" } },
            new Stand { Name = "Killer Queen",
                Description = "Превращает предметы в бомбы.",
                Ability = "Превращение в бомбу при касании",
                Stats = new StandStats { DestructivePower="A", Speed="B", Range="D", Stamina="B", Precision="B", DevelopmentPotential="A" } },
            new Stand { Name = "Star Platinum",
                Description = "Феноменальная сила, реакция и точность.",
                Ability = "Сверхскорость и точность ближнего боя",
                Stats = new StandStats { DestructivePower="A", Speed="A", Range="C", Stamina="A", Precision="A", DevelopmentPotential="A" } },
            new Stand { Name = "Hierophant Green",
                Description = "Дальнобойный, щупальца и изумруды.",
                Ability = "Изумрудный поток и разведка щупальцами",
                Stats = new StandStats { DestructivePower="C", Speed="B", Range="A", Stamina="B", Precision="C", DevelopmentPotential="D" } },
            new Stand { Name = "Crazy Diamond",
                Description = "Восстанавливает предметы и лечит.",
                Ability = "Восстановление и лечение",
                Stats = new StandStats { DestructivePower="A", Speed="A", Range="D", Stamina="B", Precision="B", DevelopmentPotential="A" } },
            new Stand { Name = "King Crimson",
                Description = "Стирает время.",
                Ability = "Стирание времени и предвидение",
                Stats = new StandStats { DestructivePower="A", Speed="A", Range="D", Stamina="A", Precision="A", DevelopmentPotential="A" } }
        });
    }
}