using JoJoRace.Domain.Models;
using JoJoRace.Infrastructure.Mongo;
using MongoDB.Driver;

namespace JoJoRace.Infrastructure.Migrations;

public class M002_SeedPools : IMigration
{
    public string Name => "002_seed_pools";

    public async Task UpAsync(MongoContext ctx)
    {
        if (await ctx.FirstNames.CountDocumentsAsync(FilterDefinition<PoolItem>.Empty) == 0)
        {
            var names = new[]
            {
                "Джотаро", "Джозеф", "Джонатан", "Джоске", "Джорно", "Джолин",
                "Джонни", "Джойди", "Абдул", "Какиоин", "Рохан", "Окуясу",
                "Польнарефф", "Игги", "Дьяволо", "Пуччи", "Валентайн", "Кире",
                "Дио", "Цезарь", "Лиза", "Сузи", "Эрина", "Тонпети", "Ризе"
            };
            await ctx.FirstNames.InsertManyAsync(names.Select(n => new PoolItem { Value = n }));
        }

        if (await ctx.Motivations.CountDocumentsAsync(FilterDefinition<PoolItem>.Empty) == 0)
        {
            var motivations = new[]
            {
                "Желание спасти семью от смертельной болезни",
                "Желание вернуть утраченную память",
                "Желание стать сильнейшим в мире",
                "Желание отомстить за павшего наставника",
                "Желание найти брата, пропавшего много лет назад",
                "Желание обрести бессмертие",
                "Желание доказать, что я достоин наследия рода",
                "Желание остановить войну в родной стране",
                "Желание вернуть любимого человека к жизни",
                "Желание узнать правду о своём происхождении",
                "Желание защитить всех, кого люблю",
                "Желание вылечить собственную неизлечимую болезнь"
            };
            await ctx.Motivations.InsertManyAsync(motivations.Select(m => new PoolItem { Value = m }));
        }
        
    }
}