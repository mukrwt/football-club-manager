namespace FootballClubManager.Api.Models;

public class Position
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; // e.g. "Center-Back", "Striker"

    public int PositionGroupId { get; set; }
    public PositionGroup PositionGroup { get; set; } = null!;

    public ICollection<Player> Players { get; set; } = new List<Player>();
}
