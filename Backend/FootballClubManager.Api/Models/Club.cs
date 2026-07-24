namespace FootballClubManager.Api.Models;

public class Club
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? FanbaseName { get; set; }
    public string? StadiumName { get; set; }
    public int? StadiumCapacity { get; set; }
    public int? FoundedYear { get; set; }

    public int CountryId { get; set; }
    public Country Country { get; set; } = null!;

    public int ManagerId { get; set; }
    public User Manager { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Player> Players { get; set; } = new List<Player>();
}
