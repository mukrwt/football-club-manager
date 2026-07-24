using FootballClubManager.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace FootballClubManager.Api.Data;

public static class DbInitializer
{
    /// <summary>
    /// Runs on startup. Applies pending migrations and, if no users exist yet,
    /// creates the very first SuperManager account with a BCrypt-hashed password.
    /// CHANGE the default username/password below (or better, set them via
    /// appsettings/user-secrets) before running this for real.
    /// </summary>
    public static void SeedFirstUser(ApplicationDbContext context, IConfiguration config)
    {
        context.Database.Migrate();

        if (context.Users.Any())
            return; // already seeded, do nothing

        var seedUsername = config["FirstAdmin:Username"] ?? "admin";
        var seedPassword = config["FirstAdmin:Password"] ?? "ChangeMe123!";

        var admin = new User
        {
            FirstName = "Super",
            LastName = "Admin",
            Username = seedUsername,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(seedPassword),
            Role = UserRole.SuperManager,
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(admin);
        context.SaveChanges();

        Console.WriteLine($"[DbInitializer] Seeded first SuperManager user '{seedUsername}'. " +
                           "Change this password after first login / update appsettings.");
    }
}
