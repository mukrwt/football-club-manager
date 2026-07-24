namespace FootballClubManager.Api.Models;

public class PositionGroup
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; // Goalkeeper, Defender, Midfielder, Forward

    public ICollection<Position> Positions { get; set; } = new List<Position>();
}
