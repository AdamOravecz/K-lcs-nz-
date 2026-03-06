using static Kolcsonzo.Dtos.UserDtos;

namespace Kolcsonzo.Services
{
	public interface IUserService
	{
		Task RegisterAsync(RegisterDto dto);
		Task<string> LoginAsync(LoginDto dto);
	}
}
