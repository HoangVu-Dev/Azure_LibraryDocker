using Azure_LibraryManagement.Data;
using Azure_LibraryManagement.DTOs;
using Azure_LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Azure_LibraryManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _db;

    public CategoriesController(AppDbContext db) => _db = db;

    // GET: api/Categories — hiển thị danh sách thể loại
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAll()
    {
        var list = await _db.Categories
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .Select(c => new CategoryDto(c.Id, c.Name, c.Books.Count))
            .ToListAsync();
        return Ok(list); // 200
    }

    // GET: api/Categories/5 — một thể loại
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoryDto>> GetById(int id)
    {
        var category = await _db.Categories
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CategoryDto(c.Id, c.Name, c.Books.Count))
            .FirstOrDefaultAsync();
        return category == null
            ? NotFound(new { message = $"Không tìm thấy thể loại Id={id}." }) // 404
            : Ok(category);
    }

    // POST: api/Categories — thêm thể loại
    [HttpPost]
    public async Task<ActionResult<CategoryDto>> Create(CategoryCreateDto dto)
    {
        var name = dto.Name.Trim();
        if (await _db.Categories.AnyAsync(c => c.Name == name))
            return Conflict(new { message = $"Thể loại \"{name}\" đã tồn tại." }); // 409

        var category = new Category { Name = name };
        _db.Categories.Add(category);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = category.Id },
            new CategoryDto(category.Id, category.Name, 0)); // 201
    }
}