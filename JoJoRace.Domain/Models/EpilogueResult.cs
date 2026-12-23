namespace JoJoRace.Domain.Models;

public class EpilogueResult
{
    public int DeathAge { get; set; }
    public string Cause { get; set; } = "";
    public List<string> Lines { get; set; } = new();
}