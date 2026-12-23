namespace JoJoRace.Domain.Models;

public enum BattleAction { Attack = 0, Block = 1, Counter = 2 }
public enum BattleOutcome { AttackerWins, DefenderWins, Exchange, Blocked, Countered }

public class BattleRoundRequest
{
    public string AttackerId { get; set; } = "";
    public string DefenderId { get; set; } = "";
    public BattleAction AttackerAction { get; set; }
    public BattleAction DefenderAction { get; set; }
    public bool UseStand { get; set; }
}

public class BattleRoundResult
{
    public BattleAction AttackerAction { get; set; }
    public BattleAction DefenderAction { get; set; }
    public BattleOutcome Outcome { get; set; }
    public int DamageToAttacker { get; set; }
    public int DamageToDefender { get; set; }
    public int AttackerStamina { get; set; }
    public int DefenderStamina { get; set; }
    public int AttackerHealth { get; set; }
    public int DefenderHealth { get; set; }
    public string Description { get; set; } = "";
}