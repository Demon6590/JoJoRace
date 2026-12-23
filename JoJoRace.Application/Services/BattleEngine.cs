using JoJoRace.Domain.Models;

namespace JoJoRace.Application.Services;

public class BattleEngine
{
    public BattleRoundResult Resolve(
        Character attacker, Character defender,
        BattleAction attackerAction, BattleAction defenderAction,
        bool useStand, Stand? attackerStand, Stand? defenderStand)
    {
        int atkCost = Cost(attackerAction) + (useStand ? 15 : 0);
        int defCost = Cost(defenderAction);

        bool attackerExhausted = attacker.Stats.Stamina < atkCost;
        bool defenderExhausted = defender.Stats.Stamina < defCost;

        if (attackerExhausted) attackerAction = BattleAction.Block;
        attacker.Stats.Stamina = Math.Max(0, attacker.Stats.Stamina - Math.Min(atkCost, attacker.Stats.Stamina));

        if (defenderExhausted) defenderAction = BattleAction.Block;
        defender.Stats.Stamina = Math.Max(0, defender.Stats.Stamina - Math.Min(defCost, defender.Stats.Stamina));

        int baseAtk = 10 + attacker.Stats.Strength / 2;
        int baseDef = 10 + defender.Stats.Strength / 2;

        int atkBonus = 0, defBonus = 0;
        if (useStand && attackerStand != null) { atkBonus = 15; baseAtk = (int)(baseAtk * 1.5); }
        if (defenderStand != null && attackerStand == null) defBonus = 15;

        if (attacker.Stats.HasHamon && defender.Race == RaceType.Vampire) baseAtk *= 2;
        if (attacker.Race == RaceType.Vampire && IsDay()) baseAtk /= 2;

        int dmgDef = 0, dmgAtk = 0;
        BattleOutcome outcome;

        switch ((attackerAction, defenderAction))
        {
            case (BattleAction.Attack, BattleAction.Attack):
                dmgDef = baseAtk + atkBonus; dmgAtk = baseDef + defBonus;
                outcome = BattleOutcome.Exchange; break;
            case (BattleAction.Attack, BattleAction.Block):
                dmgDef = 0; outcome = BattleOutcome.Blocked; break;
            case (BattleAction.Attack, BattleAction.Counter):
                dmgAtk = (baseDef + defBonus) * 2; outcome = BattleOutcome.Countered; break;
            case (BattleAction.Block, BattleAction.Attack):
                dmgAtk = 0; outcome = BattleOutcome.Blocked; break;
            case (BattleAction.Block, BattleAction.Block):
                outcome = BattleOutcome.Blocked; break;
            case (BattleAction.Block, BattleAction.Counter):
                dmgAtk = baseDef + defBonus; outcome = BattleOutcome.Countered; break;
            case (BattleAction.Counter, BattleAction.Attack):
                dmgDef = baseAtk + atkBonus; outcome = BattleOutcome.AttackerWins; break;
            case (BattleAction.Counter, BattleAction.Block):
                dmgAtk = baseDef + defBonus; outcome = BattleOutcome.DefenderWins; break;
            case (BattleAction.Counter, BattleAction.Counter):
                dmgDef = baseAtk + atkBonus; dmgAtk = baseDef + defBonus;
                outcome = BattleOutcome.Exchange; break;
            default:
                outcome = BattleOutcome.Blocked; break;
        }

        defender.Stats.Health = Math.Max(0, defender.Stats.Health - dmgDef);
        attacker.Stats.Health = Math.Max(0, attacker.Stats.Health - dmgAtk);

        // Истощение: если оба без выносливости — оба теряют HP
        if (attackerExhausted && defenderExhausted)
        {
            attacker.Stats.Health = Math.Max(0, attacker.Stats.Health - 5);
            defender.Stats.Health = Math.Max(0, defender.Stats.Health - 5);
            dmgAtk += 5; dmgDef += 5;
            outcome = BattleOutcome.Exchange;
        }
        else if (attackerExhausted)
        {
            attacker.Stats.Health = Math.Max(0, attacker.Stats.Health - 3);
            dmgAtk += 3;
        }
        else if (defenderExhausted)
        {
            defender.Stats.Health = Math.Max(0, defender.Stats.Health - 3);
            dmgDef += 3;
        }

        if (defender.Stats.Health == 0) defender.IsAlive = false;
        if (attacker.Stats.Health == 0) attacker.IsAlive = false;
        return new BattleRoundResult
        {
            AttackerAction = attackerAction,
            DefenderAction = defenderAction,
            Outcome = outcome,
            DamageToAttacker = dmgAtk,
            DamageToDefender = dmgDef,
            AttackerStamina = attacker.Stats.Stamina,
            DefenderStamina = defender.Stats.Stamina,
            AttackerHealth = attacker.Stats.Health,
            DefenderHealth = defender.Stats.Health,
            Description = Describe(outcome, attacker, defender, dmgAtk, dmgDef, useStand)
        };
    }

    private static int Cost(BattleAction a) => a switch
    {
        BattleAction.Attack => 10,
        BattleAction.Block => 5,
        BattleAction.Counter => 15,
        _ => 0
    };

    private static bool IsDay() => DateTime.UtcNow.Hour is >= 6 and < 18;

    private static string Describe(BattleOutcome o, Character a, Character d,
        int dmgA, int dmgD, bool useStand) => o switch
    {
        BattleOutcome.Exchange =>
            $"⚔️ {a.Name} бросается вперёд, но {d.Name} отвечает тем же! " +
            $"Удар за ударом — {a.Name} теряет {dmgA} HP, {d.Name} теряет {dmgD} HP.",

        BattleOutcome.Blocked =>
            $"🛡 {d.Name} вовремя поднимает блок. Атака {a.Name} разбивается о защиту — " +
            $"ни царапины. Противник лишь усмехается.",

        BattleOutcome.Countered =>
            $"💥 {d.Name} читает движение {a.Name} и наносит контратаку! " +
            $"Мощный удар отбрасывает {a.Name} назад — {dmgA} урона.",

        BattleOutcome.AttackerWins =>
            $"{(useStand ? "👊 Стенд " + a.Name + " обрушивает град ударов!" : "👊 " + a.Name + " наносит точный удар!")} " +
            $"{d.Name} получает {dmgD} урона и пошатывается.",

        BattleOutcome.DefenderWins =>
            $"🤜 {d.Name} перехватывает инициативу и наносит удар — {dmgA} урона {a.Name}.",

        _ => ""
    };
}