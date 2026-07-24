using FootballClubManager.Api.Data;
using FootballClubManager.Api.DTOs;
using FootballClubManager.Api.Models;
using FootballClubManager.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FootballClubManager.Api.Controllers;

[ApiController]
[Route("api/clubs")]
[Authorize]
public class ClubsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ClubsController(ApplicationDbContext context)
    {
        _context = context;
    }

    private IQueryable<Club> ScopedClubs()
    {
        var query = _context.Clubs
            .Include(c => c.Country)
            .Include(c => c.Manager)
            .Include(c => c.Players)
            .AsQueryable();

        if (!User.IsSuperManager())
        {
            var userId = User.GetUserId();
            query = query.Where(c => c.ManagerId == userId);
        }

        return query;
    }

    // GET /api/clubs
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClubResponse>>> GetAll()
    {
        var clubs = await ScopedClubs().OrderBy(c => c.Name).ToListAsync();
        return Ok(clubs.Select(c => c.ToResponse()));
    }

    // GET /api/clubs/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClubResponse>> GetById(int id)
    {
        var club = await ScopedClubs().FirstOrDefaultAsync(c => c.Id == id);
        if (club is null) return NotFound();
        return club.ToResponse();
    }

    // POST /api/clubs
    [HttpPost]
    public async Task<ActionResult<ClubResponse>> Create(ClubUpsertRequest request)
    {
        var countryExists = await _context.Countries.AnyAsync(c => c.Id == request.CountryId);
        if (!countryExists) return BadRequest(new { message = "Invalid CountryId." });

        // Regular managers can only create clubs for themselves.
        // SuperManager can optionally assign to a specific manager via ManagerId.
        int managerId;
        if (User.IsSuperManager() && request.ManagerId.HasValue)
        {
            var managerExists = await _context.Users.AnyAsync(u => u.Id == request.ManagerId.Value);
            if (!managerExists) return BadRequest(new { message = "Invalid ManagerId." });
            managerId = request.ManagerId.Value;
        }
        else
        {
            managerId = User.GetUserId();
        }

        var club = new Club
        {
            Name = request.Name,
            FanbaseName = request.FanbaseName,
            StadiumName = request.StadiumName,
            StadiumCapacity = request.StadiumCapacity,
            FoundedYear = request.FoundedYear,
            CountryId = request.CountryId,
            ManagerId = managerId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Clubs.Add(club);
        await _context.SaveChangesAsync();

        await _context.Entry(club).Reference(c => c.Country).LoadAsync();
        await _context.Entry(club).Reference(c => c.Manager).LoadAsync();

        return CreatedAtAction(nameof(GetById), new { id = club.Id }, club.ToResponse());
    }

    // PUT /api/clubs/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ClubUpsertRequest request)
    {
        var club = await ScopedClubs().FirstOrDefaultAsync(c => c.Id == id);
        if (club is null) return NotFound();

        var countryExists = await _context.Countries.AnyAsync(c => c.Id == request.CountryId);
        if (!countryExists) return BadRequest(new { message = "Invalid CountryId." });

        club.Name = request.Name;
        club.FanbaseName = request.FanbaseName;
        club.StadiumName = request.StadiumName;
        club.StadiumCapacity = request.StadiumCapacity;
        club.FoundedYear = request.FoundedYear;
        club.CountryId = request.CountryId;

        // Only a SuperManager may reassign a club to a different manager
        if (User.IsSuperManager() && request.ManagerId.HasValue)
        {
            var managerExists = await _context.Users.AnyAsync(u => u.Id == request.ManagerId.Value);
            if (!managerExists) return BadRequest(new { message = "Invalid ManagerId." });
            club.ManagerId = request.ManagerId.Value;
        }

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/clubs/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var club = await ScopedClubs().FirstOrDefaultAsync(c => c.Id == id);
        if (club is null) return NotFound();

        // Players.ClubId will be set to null automatically (see OnDelete(SetNull) in DbContext)
        _context.Clubs.Remove(club);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
