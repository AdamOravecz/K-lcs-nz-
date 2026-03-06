using static Kolcsonzo.Dtos.BookDtos;

namespace Kolcsonzo.Services
{
	public interface IBookService
	{
		Task AddBookAsync(CreateBookDto dto);
		Task<bool> BorrowBookAsync(int bookId, int userId);
		Task<List<BorrowedBookResponseDto>> GetBorrowedBooksAsync();
	}
}
