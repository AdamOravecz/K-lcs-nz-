using Kolcsonzo.Models;
using Kolcsonzo.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using static Kolcsonzo.Dtos.UserDtos;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
	private readonly IUserService _userService;
	private readonly ApplicationDbContext _context;

	public AuthController(IUserService userService, ApplicationDbContext context)
	{
		_userService = userService;
		_context = context;
	}

	[HttpPost("/api/users/register")]
	public async Task<IActionResult> Register(RegisterDto dto)
	{
		await _userService.RegisterAsync(dto); 
		return Ok(new { message = "Sikeres regisztráció" });
	}

	[HttpPost("login")]
	public async Task<IActionResult> Login(LoginDto dto)
	{
		var user = _context.Users.FirstOrDefault(u => u.Username == dto.Username);
		if (user == null) return Unauthorized("Hibás adatok");

		var hasher = new PasswordHasher<User>();
		var result = hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);

		if (result == PasswordVerificationResult.Failed) return Unauthorized("Hibás adatok");

		var claims = new[] {
			new Claim(ClaimTypes.Name, user.Username),
			new Claim("UserId", user.Id.ToString())
		};

		var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("NagyonTitkosSzuperBiztonsagosKulcs123!"));
		var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

		var token = new JwtSecurityToken(
			claims: claims,
			expires: DateTime.Now.AddHours(3),
			signingCredentials: creds
		);

		return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token) });
	}
}