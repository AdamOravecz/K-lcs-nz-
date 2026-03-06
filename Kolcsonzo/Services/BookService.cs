using Kolcsonzo.Models;
using Microsoft.EntityFrameworkCore;
using static Kolcsonzo.Dtos.BookDtos;

namespace Kolcsonzo.Services
{
	public class BookService : IBookService
	{
		private readonly ApplicationDbContext _context;
		public BookService(ApplicationDbContext context) => _context = context;

		public async Task AddBookAsync(CreateBookDto dto)
		{
			_context.Books.Add(new Book { Title = dto.Title, Author = dto.Author });
			await _context.SaveChangesAsync();
		}

		public async Task<bool> BorrowBookAsync(int bookId, int userId)
		{
			var book = await _context.Books.FindAsync(bookId);
			if (book == null) return false;
			book.UserId = userId; 
			await _context.SaveChangesAsync();
			return true;
		}

		public async Task<List<BorrowedBookResponseDto>> GetBorrowedBooksAsync()
		{
			return await _context.Books
				.Include(b => b.User)
				.Where(b => b.UserId != null)
				.Select(b => new BorrowedBookResponseDto(b.Title, b.Author, b.User.Username))
				.ToListAsync();
		}
	}
}
