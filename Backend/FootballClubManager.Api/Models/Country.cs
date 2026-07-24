namespace FootballClubManager.Api.Models;

public class Country
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; } // ISO code, e.g. "ENG", "BRA" (optional)

    public ICollection<Club> Clubs { get; set; } = new List<Club>();
    public ICollection<Player> Players { get; set; } = new List<Player>();
}
