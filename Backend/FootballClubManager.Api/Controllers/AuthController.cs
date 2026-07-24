using FootballClubManager.Api.Data;
using FootballClubManager.Api.DTOs;
using FootballClubManager.Api.Models;
using FootballClubManager.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FootballClubManager.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly TokenService _tokenService;

    public AuthController(ApplicationDbContext context, TokenService tokenService)
    {
        _context = context;
        _tokenService = tokenService;
    }

    // POST /api/auth/login
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Username == request.Username);

        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            // Same error for "no such user" and "wrong password" - don't leak which one
            return Unauthorized(new { message = "Invalid username or password." });
        }

        var token = _tokenService.CreateToken(user);

        return Ok(new LoginResponse(token, user.Username, user.FirstName, user.LastName, user.Role.ToString()));
    }

    // POST /api/auth/register
    // Any logged-in user can create a new Manager account.
    // Only a SuperManager can create another SuperManager (IsSuperManager flag).
    [HttpPost("register")]
    [Authorize]
    public async Task<ActionResult<UserResponse>> Register(CreateUserRequest request)
    {
        var callerRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        if (request.IsSuperManager && callerRole != nameof(UserRole.SuperManager))
        {
            return Forbid();
        }

        if (await _context.Users.AnyAsync(u => u.Username == request.Username))
        {
            return Conflict(new { message = "Username is already taken." });
        }

        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 6)
        {
            return BadRequest(new { message = "Password must be at least 6 characters." });
        }

        var newUser = new User
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Username = request.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = request.IsSuperManager ? UserRole.SuperManager : UserRole.Manager,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(newUser);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = newUser.Id }, newUser.ToResponse());
    }

    // GET /api/auth/users/{id}
    [HttpGet("users/{id:int}")]
    [Authorize]
    public async Task<ActionResult<UserResponse>> GetById(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user is null) return NotFound();
        return user.ToResponse();
    }

    // GET /api/auth/users  (SuperManager only - list all managers)
    [HttpGet("users")]
    [Authorize(Roles = nameof(UserRole.SuperManager))]
    public async Task<ActionResult<IEnumerable<UserResponse>>> GetAll()
    {
        var users = await _context.Users.OrderBy(u => u.Username).ToListAsync();
        return Ok(users.Select(u => u.ToResponse()));
    }
}
