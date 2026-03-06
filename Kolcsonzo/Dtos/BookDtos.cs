namespace Kolcsonzo.Dtos
{
	public class BookDtos
	{
		public record CreateBookDto(string Title, string Author);
		public record BorrowedBookResponseDto(string Title, string Author, string BorrowerName);
	}
}
