using JoJoRace.Domain.Models;
using JoJoRace.Infrastructure.Mongo;
using MongoDB.Driver;

namespace JoJoRace.Infrastructure.Migrations;

public class M004_SeedWishes : IMigration
{
    public string Name => "004_seed_wishes";

    public async Task UpAsync(MongoContext ctx)
    {
        if (await ctx.Wishes.CountDocumentsAsync(FilterDefinition<Wish>.Empty) > 0) return;

        await ctx.Wishes.InsertManyAsync(new[]
        {
            new Wish { Text = "Бессмертие", Epilogue = "Вы обрели вечную жизнь, но с ней пришла вечная тоска." },
            new Wish { Text = "Вернуть любимого человека", Epilogue = "Он вернулся. Но помнит ли он вас?" },
            new Wish { Text = "Мировое господство", Epilogue = "Мир у ваших ног. Но кто теперь вас остановит?" },
            new Wish { Text = "Исцелить все болезни", Epilogue = "Человечество благодарно. Но природа не прощает вмешательства." },
            new Wish { Text = "Узнать истину о мире", Epilogue = "Истина оказалась страшнее, чем вы думали." },
            new Wish { Text = "Стать сильнейшим", Epilogue = "Вы сильны. Но всегда найдётся тот, кто сильнее." }
        });
    }
}