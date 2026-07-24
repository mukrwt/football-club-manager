using System.Security.Claims;
using FootballClubManager.Api.Models;

namespace FootballClubManager.Api.Services;

public static class ClaimsPrincipalExtensions
{
    public static int GetUserId(this ClaimsPrincipal user)
    {
        var idClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.Parse(idClaim ?? throw new InvalidOperationException("No user id claim found."));
    }

    public static bool IsSuperManager(this ClaimsPrincipal user)
    {
        return user.FindFirst(ClaimTypes.Role)?.Value == nameof(UserRole.SuperManager);
    }
}
