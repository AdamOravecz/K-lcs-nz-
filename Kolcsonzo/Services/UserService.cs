using Kolcsonzo.Models;
using Microsoft.AspNetCore.Identity;
using static Kolcsonzo.Dtos.UserDtos;

namespace Kolcsonzo.Services
{
	public class UserService : IUserService
	{
		private readonly ApplicationDbContext _context;
		private readonly PasswordHasher<User> _hasher;

		public UserService(ApplicationDbContext context)
		{
			_context = context;
			_hasher = new PasswordHasher<User>(); 
		}

		public async Task RegisterAsync(RegisterDto dto)
		{
			var user = new User
			{
				Username = dto.Username,
				Email = dto.Email,
				Role = "User",

				Salt = Guid.NewGuid().ToString()
			};

			var hasher = new PasswordHasher<User>();
			user.PasswordHash = hasher.HashPassword(user, dto.Password);
    
    _context.Users.Add(user);
			await _context.SaveChangesAsync(); 
		}

		public async Task<string> LoginAsync(LoginDto dto)
		{
			return "generalt_jwt_token";
		}
	}
}
