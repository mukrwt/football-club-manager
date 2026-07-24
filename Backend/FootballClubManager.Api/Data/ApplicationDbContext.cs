using FootballClubManager.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FootballClubManager.Api.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Club> Clubs => Set<Club>();
    public DbSet<Player> Players => Set<Player>();
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<Position> Positions => Set<Position>();
    public DbSet<PositionGroup> PositionGroups => Set<PositionGroup>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ---- User ----
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();

        modelBuilder.Entity<User>()
            .Property(u => u.Role)
            .HasConversion<string>()
            .HasMaxLength(50);

        // ---- Club ----
        modelBuilder.Entity<Club>()
            .HasOne(c => c.Manager)
            .WithMany(u => u.Clubs)
            .HasForeignKey(c => c.ManagerId)
            .OnDelete(DeleteBehavior.Restrict); // don't allow deleting a user who owns clubs

        modelBuilder.Entity<Club>()
            .HasOne(c => c.Country)
            .WithMany(co => co.Clubs)
            .HasForeignKey(c => c.CountryId)
            .OnDelete(DeleteBehavior.Restrict);

        // ---- Player ----
        modelBuilder.Entity<Player>()
            .HasOne(p => p.Club)
            .WithMany(c => c.Players)
            .HasForeignKey(p => p.ClubId)
            .OnDelete(DeleteBehavior.SetNull); // deleting a club sets player.ClubId to null

        modelBuilder.Entity<Player>()
            .HasOne(p => p.Nationality)
            .WithMany(co => co.Players)
            .HasForeignKey(p => p.NationalityId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Player>()
            .HasOne(p => p.Position)
            .WithMany(pos => pos.Players)
            .HasForeignKey(p => p.PositionId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Player>()
            .Property(p => p.MarketValue)
            .HasColumnType("decimal(18,2)");

        // ---- Position / PositionGroup ----
        modelBuilder.Entity<Position>()
            .HasOne(p => p.PositionGroup)
            .WithMany(g => g.Positions)
            .HasForeignKey(p => p.PositionGroupId)
            .OnDelete(DeleteBehavior.Cascade);

        // ================== SEED DATA ==================

        // Position Groups
        modelBuilder.Entity<PositionGroup>().HasData(
            new PositionGroup { Id = 1, Name = "Goalkeeper" },
            new PositionGroup { Id = 2, Name = "Defender" },
            new PositionGroup { Id = 3, Name = "Midfielder" },
            new PositionGroup { Id = 4, Name = "Forward" }
        );

        // Positions (sub-positions), Winger sits under Forward per your call
        modelBuilder.Entity<Position>().HasData(
            new Position { Id = 1, Name = "Goalkeeper", PositionGroupId = 1 },

            new Position { Id = 2, Name = "Center-Back", PositionGroupId = 2 },
            new Position { Id = 3, Name = "Full-Back", PositionGroupId = 2 },
            new Position { Id = 4, Name = "Wing-Back", PositionGroupId = 2 },

            new Position { Id = 5, Name = "Defensive Midfielder", PositionGroupId = 3 },
            new Position { Id = 6, Name = "Central Midfielder", PositionGroupId = 3 },
            new Position { Id = 7, Name = "Attacking Midfielder", PositionGroupId = 3 },

            new Position { Id = 8, Name = "Winger", PositionGroupId = 4 },
            new Position { Id = 9, Name = "Striker", PositionGroupId = 4 },
            new Position { Id = 10, Name = "Center-Forward", PositionGroupId = 4 }
        );

        // Starter countries - add more later via the Countries table
        modelBuilder.Entity<Country>().HasData(
            new Country { Id = 1, Name = "England", Code = "ENG" },
            new Country { Id = 2, Name = "Spain", Code = "ESP" },
            new Country { Id = 3, Name = "Germany", Code = "GER" },
            new Country { Id = 4, Name = "Italy", Code = "ITA" },
            new Country { Id = 5, Name = "France", Code = "FRA" },
            new Country { Id = 6, Name = "Portugal", Code = "POR" },
            new Country { Id = 7, Name = "Netherlands", Code = "NED" },
            new Country { Id = 8, Name = "Brazil", Code = "BRA" },
            new Country { Id = 9, Name = "Argentina", Code = "ARG" },
            new Country { Id = 10, Name = "United States", Code = "USA" }
        );

        // Note: first SuperManager user is NOT seeded here via HasData because
        // the password hash is generated at runtime with BCrypt (HasData needs
        // static values). See DbInitializer.cs - it creates the user on startup
        // if the Users table is empty.
    }
}
