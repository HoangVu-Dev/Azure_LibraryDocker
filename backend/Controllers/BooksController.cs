using Azure_LibraryManagement.Data;
using Azure_LibraryManagement.DTOs;
using Azure_LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Azure_LibraryManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly AppDbContext _db;

    public BooksController(AppDbContext db) => _db = db;

    // Chuyển Book -> BookDto kèm tên thể loại (sắp xếp phải làm TRƯỚC khi gọi hàm này)
    private static IQueryable<BookDto> ToDto(IQueryable<Book> query) =>
        query.Select(b => new BookDto(
            b.Id, b.Title, b.Author, b.Price, b.Quantity, b.CategoryId, b.Category.Name));

    // ===================== BÀI 2 · CRUD SÁCH =====================

    // GET: api/Books — xem danh sách sách kèm tên thể loại
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookDto>>> GetAll()
    {
        var list = await ToDto(_db.Books.AsNoTracking().OrderBy(b => b.Id)).ToListAsync();
        return Ok(list); // 200
    }

    // GET: api/Books/5 — xem một sách
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookDto>> GetById(int id)
    {
        var book = await ToDto(_db.Books.AsNoTracking().Where(b => b.Id == id)).FirstOrDefaultAsync();
        return book == null
            ? NotFound(new { message = $"Không tìm thấy sách Id={id}." }) // 404
            : Ok(book);
    }

    // POST: api/Books — thêm sách
    [HttpPost]
    public async Task<ActionResult<BookDto>> Create(BookSaveDto dto)
    {
        if (!await _db.Categories.AnyAsync(c => c.Id == dto.CategoryId))
            return BadRequest(new { message = $"Thể loại Id={dto.CategoryId} không tồn tại." }); // 400

        var book = new Book
        {
            Title = dto.Title.Trim(),
            Author = dto.Author.Trim(),
            Price = dto.Price,
            Quantity = dto.Quantity,
            CategoryId = dto.CategoryId
        };
        _db.Books.Add(book);
        await _db.SaveChangesAsync();

        var result = await ToDto(_db.Books.AsNoTracking().Where(b => b.Id == book.Id)).FirstAsync();
        return CreatedAtAction(nameof(GetById), new { id = book.Id }, result); // 201
    }

    // PUT: api/Books/5 — sửa sách
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, BookSaveDto dto)
    {
        var book = await _db.Books.FindAsync(id);
        if (book == null)
            return NotFound(new { message = $"Không tìm thấy sách Id={id}." }); // 404

        if (!await _db.Categories.AnyAsync(c => c.Id == dto.CategoryId))
            return BadRequest(new { message = $"Thể loại Id={dto.CategoryId} không tồn tại." }); // 400

        book.Title = dto.Title.Trim();
        book.Author = dto.Author.Trim();
        book.Price = dto.Price;
        book.Quantity = dto.Quantity;
        book.CategoryId = dto.CategoryId;
        await _db.SaveChangesAsync();

        return NoContent(); // 204
    }

    // DELETE: api/Books/5 — xóa sách
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book == null)
            return NotFound(new { message = $"Không tìm thấy sách Id={id}." }); // 404

        _db.Books.Remove(book);
        await _db.SaveChangesAsync();
        return NoContent(); // 204
    }

    // ===================== BÀI 3 · TRUY VẤN =====================

    // GET: api/Books/search?keyword=nguyen — tìm theo tên sách hoặc tác giả
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<BookDto>>> Search([FromQuery] string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return BadRequest(new { message = "Hãy nhập từ khóa tìm kiếm." }); // 400

        var kw = keyword.Trim();
        var query = _db.Books.AsNoTracking()
            .Where(b => b.Title.Contains(kw) || b.Author.Contains(kw))
            .OrderBy(b => b.Title);
        return Ok(await ToDto(query).ToListAsync()); // 200
    }

    // GET: api/Books/by-category/2 — lọc sách theo thể loại
    [HttpGet("by-category/{categoryId:int}")]
    public async Task<ActionResult<IEnumerable<BookDto>>> GetByCategory(int categoryId)
    {
        if (!await _db.Categories.AnyAsync(c => c.Id == categoryId))
            return NotFound(new { message = $"Không tìm thấy thể loại Id={categoryId}." }); // 404

        var query = _db.Books.AsNoTracking()
            .Where(b => b.CategoryId == categoryId)
            .OrderBy(b => b.Title);
        return Ok(await ToDto(query).ToListAsync()); // 200
    }

    // GET: api/Books/price-range?min=50000&max=150000 — lọc theo khoảng giá
    [HttpGet("price-range")]
    public async Task<ActionResult<IEnumerable<BookDto>>> GetByPriceRange([FromQuery] decimal min, [FromQuery] decimal max)
    {
        if (min < 0 || max < 0)
            return BadRequest(new { message = "Giá không được âm." }); // 400
        if (min > max)
            return BadRequest(new { message = "Giá tối thiểu phải nhỏ hơn hoặc bằng giá tối đa." }); // 400

        var query = _db.Books.AsNoTracking()
            .Where(b => b.Price >= min && b.Price <= max)
            .OrderBy(b => b.Price);
        return Ok(await ToDto(query).ToListAsync()); // 200
    }
}