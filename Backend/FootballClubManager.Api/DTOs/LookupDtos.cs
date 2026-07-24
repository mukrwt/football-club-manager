namespace FootballClubManager.Api.DTOs;

public record CountryResponse(int Id, string Name, string? Code);

public record PositionResponse(int Id, string Name, int PositionGroupId, string PositionGroupName);

public record PositionGroupResponse(int Id, string Name);
