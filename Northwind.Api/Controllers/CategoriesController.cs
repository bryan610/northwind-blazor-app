
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Northwind.Api.Data;
using Northwind.Shared;

namespace Northwind.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly NorthwindContext _context;
    public CategoriesController(NorthwindContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryDto>>> GetCategories()
    {
        return await _context.Categories
            .Select(c => new CategoryDto
            {
                CategoryID = c.CategoryID,
                CategoryName = c.CategoryName,
                Description = c.Description
            })
            .ToListAsync();
    }

    // ...existing code...

    [HttpGet("{id}")]
    public async Task<ActionResult<CategoryDto>> GetCategory(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null) return NotFound();
        return new CategoryDto
        {
            CategoryID = category.CategoryID,
            CategoryName = category.CategoryName,
            Description = category.Description
        };
    }

    [HttpPost]
    public async Task<ActionResult<CategoryDto>> CreateCategory(CategoryDto dto)
    {
        var category = new Categories
        {
            CategoryName = dto.CategoryName ?? string.Empty,
            Description = dto.Description
        };
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
        dto.CategoryID = category.CategoryID;
        return CreatedAtAction(nameof(GetCategory), new { id = category.CategoryID }, dto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCategory(int id, CategoryDto dto)
    {
        if (id != dto.CategoryID) return BadRequest();
        var category = await _context.Categories.FindAsync(id);
        if (category == null) return NotFound();
        category.CategoryName = dto.CategoryName ?? string.Empty;
        category.Description = dto.Description;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null) return NotFound();
        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
