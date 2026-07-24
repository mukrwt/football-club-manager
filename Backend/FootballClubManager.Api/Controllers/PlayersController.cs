using FootballClubManager.Api.Data;
using FootballClubManager.Api.DTOs;
using FootballClubManager.Api.Models;
using FootballClubManager.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FootballClubManager.Api.Controllers;

[ApiController]
[Route("api/players")]
[Authorize]
public class PlayersController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public PlayersController(ApplicationDbContext context)
    {
        _context = context;
    }

    private IQueryable<Player> ScopedPlayers()
    {
        var query = _context.Players
            .Include(p => p.Nationality)
            .Include(p => p.Position).ThenInclude(pos => pos.PositionGroup)
            .Include(p => p.Club)
            .AsQueryable();

        if (!User.IsSuperManager())
        {
            var userId = User.GetUserId();
            // A player belongs to this manager if their club is owned by this manager.
            // Free agents (ClubId == null) are only visible to SuperManager.
            query = query.Where(p => p.Club != null && p.Club.ManagerId == userId);
        }

        return query;
    }

    // GET /api/players
    // Optional ?clubId= filter
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PlayerResponse>>> GetAll([FromQuery] int? clubId)
    {
        var query = ScopedPlayers();
        if (clubId.HasValue)
        {
            query = query.Where(p => p.ClubId == clubId.Value);
        }

        var players = await query.OrderBy(p => p.LastName).ToListAsync();
        return Ok(players.Select(p => p.ToResponse()));
    }

    // GET /api/players/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<PlayerResponse>> GetById(int id)
    {
        var player = await ScopedPlayers().FirstOrDefaultAsync(p => p.Id == id);
        if (player is null) return NotFound();
        return player.ToResponse();
    }

    // Verifies the caller is allowed to assign a player to the given club
    private async Task<bool> CanAssignToClub(int? clubId)
    {
        if (clubId is null) return true; // free agent - allowed
        if (User.IsSuperManager()) return await _context.Clubs.AnyAsync(c => c.Id == clubId);

        var userId = User.GetUserId();
        return await _context.Clubs.AnyAsync(c => c.Id == clubId && c.ManagerId == userId);
    }

    // POST /api/players
    [HttpPost]
    public async Task<ActionResult<PlayerResponse>> Create(PlayerUpsertRequest request)
    {
        if (!await _context.Countries.AnyAsync(c => c.Id == request.NationalityId))
            return BadRequest(new { message = "Invalid NationalityId." });

        if (!await _context.Positions.AnyAsync(p => p.Id == request.PositionId))
            return BadRequest(new { message = "Invalid PositionId." });

        if (!await CanAssignToClub(request.ClubId))
            return BadRequest(new { message = "Invalid ClubId, or you do not manage that club." });

        var player = new Player
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            DateOfBirth = request.DateOfBirth,
            NationalityId = request.NationalityId,
            PositionId = request.PositionId,
            HeightCm = request.HeightCm,
            WeightKg = request.WeightKg,
            JerseyNumber = request.JerseyNumber,
            ClubId = request.ClubId,
            MarketValue = request.MarketValue,
            ContractStartDate = request.ContractStartDate,
            ContractEndDate = request.ContractEndDate,
            Goals = request.Goals,
            Assists = request.Assists,
            Appearances = request.Appearances,
            YellowCards = request.YellowCards,
            RedCards = request.RedCards,
            CreatedAt = DateTime.UtcNow
        };

        _context.Players.Add(player);
        await _context.SaveChangesAsync();

        await _context.Entry(player).Reference(p => p.Nationality).LoadAsync();
        await _context.Entry(player).Reference(p => p.Position).LoadAsync();
        await _context.Entry(player.Position).Reference(pos => pos.PositionGroup).LoadAsync();
        if (player.ClubId.HasValue)
            await _context.Entry(player).Reference(p => p.Club).LoadAsync();

        return CreatedAtAction(nameof(GetById), new { id = player.Id }, player.ToResponse());
    }

    // PUT /api/players/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, PlayerUpsertRequest request)
    {
        var player = await ScopedPlayers().FirstOrDefaultAsync(p => p.Id == id);
        if (player is null) return NotFound();

        if (!await _context.Countries.AnyAsync(c => c.Id == request.NationalityId))
            return BadRequest(new { message = "Invalid NationalityId." });

        if (!await _context.Positions.AnyAsync(p => p.Id == request.PositionId))
            return BadRequest(new { message = "Invalid PositionId." });

        if (!await CanAssignToClub(request.ClubId))
            return BadRequest(new { message = "Invalid ClubId, or you do not manage that club." });

        player.FirstName = request.FirstName;
        player.LastName = request.LastName;
        player.DateOfBirth = request.DateOfBirth;
        player.NationalityId = request.NationalityId;
        player.PositionId = request.PositionId;
        player.HeightCm = request.HeightCm;
        player.WeightKg = request.WeightKg;
        player.JerseyNumber = request.JerseyNumber;
        player.ClubId = request.ClubId;
        player.MarketValue = request.MarketValue;
        player.ContractStartDate = request.ContractStartDate;
        player.ContractEndDate = request.ContractEndDate;
        player.Goals = request.Goals;
        player.Assists = request.Assists;
        player.Appearances = request.Appearances;
        player.YellowCards = request.YellowCards;
        player.RedCards = request.RedCards;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/players/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var player = await ScopedPlayers().FirstOrDefaultAsync(p => p.Id == id);
        if (player is null) return NotFound();

        _context.Players.Remove(player);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
