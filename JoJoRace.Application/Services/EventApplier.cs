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
            case "Strength":
                c.Stats.Strength = Math.Clamp(c.Stats.Strength + value, 0, 99);
                break;
            case "Speed":
                c.Stats.Speed = Math.Clamp(c.Stats.Speed + value, 0, 99);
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
                c.Caution += value;
                break;
            case "Alert":
                c.Alert += value;
                break;
            case "RestBonus":
                c.RestBonus = value > 0;
                break;
            case "StandPending":
                c.StandPending = value > 0;
                break;
            case "HamonLearn":
                c.HamonLearn = value > 0;
                c.Stats.HasHamon = true;
                break;
            case "VampireRevealChance":
                if (value > 0 && Random.Shared.NextDouble() < 0.3)
                    c.VampireRevealed = true;
                break;
        }
    }
}