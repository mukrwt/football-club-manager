using FootballClubManager.Api.Data;
using FootballClubManager.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FootballClubManager.Api.Controllers;

[ApiController]
[Route("api")]
[Authorize]
public class LookupsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public LookupsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET /api/countries
    [HttpGet("countries")]
    public async Task<ActionResult<IEnumerable<CountryResponse>>> GetCountries()
    {
        var countries = await _context.Countries
            .OrderBy(c => c.Name)
            .Select(c => new CountryResponse(c.Id, c.Name, c.Code))
            .ToListAsync();

        return Ok(countries);
    }

    // POST /api/countries  (add to the starter list as needed)
    [HttpPost("countries")]
    public async Task<ActionResult<CountryResponse>> CreateCountry(CountryResponse request)
    {
        var country = new Models.Country { Name = request.Name, Code = request.Code };
        _context.Countries.Add(country);
        await _context.SaveChangesAsync();
        return Ok(new CountryResponse(country.Id, country.Name, country.Code));
    }

    // GET /api/positions
    [HttpGet("positions")]
    public async Task<ActionResult<IEnumerable<PositionResponse>>> GetPositions()
    {
        var positions = await _context.Positions
            .Include(p => p.PositionGroup)
            .OrderBy(p => p.PositionGroupId).ThenBy(p => p.Name)
            .Select(p => new PositionResponse(p.Id, p.Name, p.PositionGroupId, p.PositionGroup.Name))
            .ToListAsync();

        return Ok(positions);
    }

    // GET /api/position-groups
    [HttpGet("position-groups")]
    public async Task<ActionResult<IEnumerable<PositionGroupResponse>>> GetPositionGroups()
    {
        var groups = await _context.PositionGroups
            .OrderBy(g => g.Id)
            .Select(g => new PositionGroupResponse(g.Id, g.Name))
            .ToListAsync();

        return Ok(groups);
    }
}
