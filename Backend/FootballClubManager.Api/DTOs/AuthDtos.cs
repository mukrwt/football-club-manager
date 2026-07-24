using FootballClubManager.Api.Models;

namespace FootballClubManager.Api.DTOs;

public record LoginRequest(string Username, string Password);

public record LoginResponse(string Token, string Username, string FirstName, string LastName, string Role);

public record CreateUserRequest(
    string FirstName,
    string LastName,
    string Username,
    string Password,
    bool IsSuperManager // frontend checkbox -> maps to Role
);

public record UserResponse(int Id, string FirstName, string LastName, string Username, string Role, DateTime CreatedAt);

public static class UserMappingExtensions
{
    public static UserResponse ToResponse(this User user) =>
        new(user.Id, user.FirstName, user.LastName, user.Username, user.Role.ToString(), user.CreatedAt);
}
