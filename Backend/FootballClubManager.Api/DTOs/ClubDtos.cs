using FootballClubManager.Api.Models;

namespace FootballClubManager.Api.DTOs;

public record ClubUpsertRequest(
    string Name,
    string? FanbaseName,
    string? StadiumName,
    int? StadiumCapacity,
    int? FoundedYear,
    int CountryId,
    int? ManagerId // only used by SuperManager to assign a club to a specific manager; ignored for regular managers
);

public record ClubResponse(
    int Id,
    string Name,
    string? FanbaseName,
    string? StadiumName,
    int? StadiumCapacity,
    int? FoundedYear,
    int CountryId,
    string CountryName,
    int ManagerId,
    string ManagerUsername,
    int PlayerCount,
    DateTime CreatedAt
);

public static class ClubMappingExtensions
{
    public static ClubResponse ToResponse(this Club club) => new(
        club.Id,
        club.Name,
        club.FanbaseName,
        club.StadiumName,
        club.StadiumCapacity,
        club.FoundedYear,
        club.CountryId,
        club.Country?.Name ?? string.Empty,
        club.ManagerId,
        club.Manager?.Username ?? string.Empty,
        club.Players?.Count ?? 0,
        club.CreatedAt
    );
}
