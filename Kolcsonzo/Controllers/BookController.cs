using Kolcsonzo.Services;
using Microsoft.AspNetCore.Mvc;
using static Kolcsonzo.Dtos.BookDtos;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
	private readonly IBookService _bookService;

	public BooksController(IBookService bookService)
	{
		_bookService = bookService;
	}

	[HttpPost]
	public async Task<IActionResult> Create(CreateBookDto dto)
	{
		await _bookService.AddBookAsync(dto);
		return Ok(new { message = "Könyv elmentve" });
	}

	[HttpPut("{id}/borrow")]
	public async Task<IActionResult> Borrow(int id, [FromBody] int userId)
	{
		var success = await _bookService.BorrowBookAsync(id, userId);
		if (!success) return NotFound("Könyv vagy felhasználó nem található");

		return Ok(new { message = "Sikeres kölcsönzés" });
	}

	[HttpGet("borrowed")]
	public async Task<ActionResult<List<BorrowedBookResponseDto>>> GetBorrowed()
	{
		var books = await _bookService.GetBorrowedBooksAsync();
		return Ok(books);
	}
}