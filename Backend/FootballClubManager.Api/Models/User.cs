namespace FootballClubManager.Api.Models;

public enum UserRole
{
    Manager,
    SuperManager
}

public class User
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Manager;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Club> Clubs { get; set; } = new List<Club>();
}
