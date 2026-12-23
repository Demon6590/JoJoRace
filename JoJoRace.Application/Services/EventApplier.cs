using JoJoRace.Domain.Models;

namespace JoJoRace.Application.Services;

public class EventApplier
{
    public void Apply(Character character, EventChoice choice)
    {
        foreach (var effect in choice.Effects)
        {
            switch (effect.Type)
            {
                case "StatChange":
                    ApplyStat(character, effect.TargetKey, effect.Value);
                    break;
                case "AddItem":
                    // предметы пока не храним — заглушка
                    break;
                case "HiddenParamChange":
                    ApplyHidden(character, effect.TargetKey, effect.Value);
                    break;
            }
        }
    }

    private static void ApplyStat(Character c, string key, int value)
    {
        switch (key)
        {
            case "Health":
                c.Stats.Health = Math.Clamp(c.Stats.Health + value, 0, c.Stats.MaxHealth);
                if (c.Stats.Health == 0) c.IsAlive = false;
                break;
            case "Stamina":
                c.Stats.Stamina = Math.Clamp(c.Stats.Stamina + value, 0, c.Stats.MaxStamina);
                break;
            case "Progress":
                c.Progress += value;
                break;
        }
    }

    private static void ApplyHidden(Character c, string key, int value)
    {
        switch (key)
        {
            case "Caution":
                break;
            case "RestBonus":
                c.RestBonus = value > 0;
                break;
            case "StandPending":
                break;
            case "VampireRevealChance":
                if (value > 0 && Random.Shared.NextDouble() < 0.3)
                    c.VampireRevealed = true;
                break;
        }
    }
}