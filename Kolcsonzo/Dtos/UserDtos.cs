namespace Kolcsonzo.Dtos
{
	public class UserDtos
	{
		public record RegisterDto(string Username, string Email, string Password);
		public record LoginDto(string Username, string Password);
		public record TokenDto(string Token);
	}
}
