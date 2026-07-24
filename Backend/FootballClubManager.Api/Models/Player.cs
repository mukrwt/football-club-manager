namespace FootballClubManager.Api.Models;

public class Player
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }

    public int NationalityId { get; set; }
    public Country Nationality { get; set; } = null!;

    public int PositionId { get; set; }
    public Position Position { get; set; } = null!;

    public int? HeightCm { get; set; }
    public int? WeightKg { get; set; }
    public int? JerseyNumber { get; set; }

    // Nullable - player can be a free agent (e.g. if their club is deleted)
    public int? ClubId { get; set; }
    public Club? Club { get; set; }

    public decimal? MarketValue { get; set; }
    public DateTime? ContractStartDate { get; set; }
    public DateTime? ContractEndDate { get; set; }

    // Performance stats
    public int Goals { get; set; }
    public int Assists { get; set; }
    public int Appearances { get; set; }
    public int YellowCards { get; set; }
    public int RedCards { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
