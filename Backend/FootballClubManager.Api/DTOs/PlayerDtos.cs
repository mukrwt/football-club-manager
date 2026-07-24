using FootballClubManager.Api.Models;

namespace FootballClubManager.Api.DTOs;

public record PlayerUpsertRequest(
    string FirstName,
    string LastName,
    DateTime DateOfBirth,
    int NationalityId,
    int PositionId,
    int? HeightCm,
    int? WeightKg,
    int? JerseyNumber,
    int? ClubId,
    decimal? MarketValue,
    DateTime? ContractStartDate,
    DateTime? ContractEndDate,
    int Goals,
    int Assists,
    int Appearances,
    int YellowCards,
    int RedCards
);

public record PlayerResponse(
    int Id,
    string FirstName,
    string LastName,
    DateTime DateOfBirth,
    int NationalityId,
    string NationalityName,
    int PositionId,
    string PositionName,
    string PositionGroupName,
    int? HeightCm,
    int? WeightKg,
    int? JerseyNumber,
    int? ClubId,
    string? ClubName,
    decimal? MarketValue,
    DateTime? ContractStartDate,
    DateTime? ContractEndDate,
    int Goals,
    int Assists,
    int Appearances,
    int YellowCards,
    int RedCards,
    DateTime CreatedAt
);

public static class PlayerMappingExtensions
{
    public static PlayerResponse ToResponse(this Player p) => new(
        p.Id,
        p.FirstName,
        p.LastName,
        p.DateOfBirth,
        p.NationalityId,
        p.Nationality?.Name ?? string.Empty,
        p.PositionId,
        p.Position?.Name ?? string.Empty,
        p.Position?.PositionGroup?.Name ?? string.Empty,
        p.HeightCm,
        p.WeightKg,
        p.JerseyNumber,
        p.ClubId,
        p.Club?.Name,
        p.MarketValue,
        p.ContractStartDate,
        p.ContractEndDate,
        p.Goals,
        p.Assists,
        p.Appearances,
        p.YellowCards,
        p.RedCards,
        p.CreatedAt
    );
}
