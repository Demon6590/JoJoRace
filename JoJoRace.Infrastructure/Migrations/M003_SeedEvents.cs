using JoJoRace.Domain.Models;
using JoJoRace.Infrastructure.Mongo;
using MongoDB.Driver;

namespace JoJoRace.Infrastructure.Migrations;

public class M003_SeedEvents : IMigration
{
    public string Name => "003_seed_events";

    public async Task UpAsync(MongoContext ctx)
    {
        if (await ctx.Events.CountDocumentsAsync(FilterDefinition<GameEvent>.Empty) > 0) return;

        await ctx.Events.InsertManyAsync(new[]
        {
            new GameEvent
            {
                Description = "Вы находите странную стрелу, торчащую из старой стены. " +
                              "Вы чувствуете странную пульсацию от стрелы, словно она хочет пронзить вас.",
                Phase = "day",
                Choices = new()
                {
                    new EventChoice { Id = 1, Text = "Принять стрелу",
                        OutcomeText = "Ты чувствуешь, что что-то изменилось в тебе. В следующем событии пробудится твой стенд.",
                        Effects = new() { new EventEffect { Type = "HiddenParamChange", TargetKey = "StandPending", Value = 1 } } },
                    new EventChoice { Id = 2, Text = "Выбросить стрелу",
                        OutcomeText = "Вы отбросили стрелу прочь. Пульсация стихла.",
                        Effects = new() { new EventEffect { Type = "HiddenParamChange", TargetKey = "Caution", Value = 1 } } },
                    new EventChoice { Id = 3, Text = "Оставить стрелу",
                        OutcomeText = "Вы спрятали стрелу. Возможно, она ещё пригодится.",
                        Effects = new() { new EventEffect { Type = "AddItem", TargetKey = "StandArrow", Value = 1 } } }
                }
            },
            new GameEvent
            {
                Description = "На рассвете вы замечаете, что можете обогнать впереди идущего.",
                Phase = "dawn",
                Choices = new()
                {
                    new EventChoice { Id = 1, Text = "Рвануть вперёд",
                        OutcomeText = "Вы обгоняете соперника!",
                        Effects = new() { new EventEffect { Type = "StatChange", TargetKey = "Progress", Value = 1 } } },
                    new EventChoice { Id = 2, Text = "Не рисковать",
                        OutcomeText = "Вы сохраняете силы.",
                        Effects = new() { new EventEffect { Type = "StatChange", TargetKey = "Stamina", Value = 5 } } }
                }
            },
            new GameEvent
            {
                Description = "Впереди показалось место отдыха. Если вы доберётесь первым — получите преимущество.",
                Phase = "day",
                Choices = new()
                {
                    new EventChoice { Id = 1, Text = "Ускориться",
                        OutcomeText = "Вы прибыли первым! Следующий отдых будет более качественным.",
                        Effects = new() { new EventEffect { Type = "HiddenParamChange", TargetKey = "RestBonus", Value = 1 } } },
                    new EventChoice { Id = 2, Text = "Идти спокойно",
                        OutcomeText = "Вы прибыли позже, но без потерь.",
                        Effects = new() { new EventEffect { Type = "StatChange", TargetKey = "Stamina", Value = 10 } } }
                }
            },
            new GameEvent
            {
                Description = "Ночь опускается на маршрут. Вы можете отдохнуть или продолжить путь.",
                Phase = "night",
                Choices = new()
                {
                    new EventChoice { Id = 1, Text = "Отдохнуть до рассвета",
                        OutcomeText = "Вы восстановили силы.",
                        Effects = new() { new EventEffect { Type = "StatChange", TargetKey = "Health", Value = 15 } } },
                    new EventChoice { Id = 2, Text = "Продолжить путь",
                        OutcomeText = "Вы продвинулись дальше, но устали.",
                        Effects = new() {
                            new EventEffect { Type = "StatChange", TargetKey = "Progress", Value = 1 },
                            new EventEffect { Type = "StatChange", TargetKey = "Stamina", Value = -15 }
                        } }
                }
            },
            new GameEvent
            {
                Description = "Вы чувствуете жажду. Кровь после победы восстановила бы силы...",
                Phase = "night",
                Choices = new()
                {
                    new EventChoice { Id = 1, Text = "Выпить кровь",
                        OutcomeText = "Вы утолили жажду. Но кто-то мог это заметить...",
                        Effects = new() {
                            new EventEffect { Type = "StatChange", TargetKey = "Health", Value = 20 },
                            new EventEffect { Type = "HiddenParamChange", TargetKey = "VampireRevealChance", Value = 1 }
                        } },
                    new EventChoice { Id = 2, Text = "Сдержаться",
                        OutcomeText = "Вы подавили жажду. Слабость отступила не сразу.",
                        Effects = new() { new EventEffect { Type = "StatChange", TargetKey = "Health", Value = -5 } } }
                }
            }
        });
    }
}