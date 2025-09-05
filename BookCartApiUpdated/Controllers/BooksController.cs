
using BookCart.Data;
using BookCart.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookCart.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Book>>> GetAll([FromQuery] int? categoryId)
    {
        var query = db.Books.AsQueryable();
        if (categoryId.HasValue) query = query.Where(b => b.CategoryId == categoryId.Value);
        var list = await query.OrderBy(b => b.Id).ToListAsync();
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Book>> GetById(int id)
    {
        var book = await db.Books.FindAsync(id);
        return book is null ? NotFound() : Ok(book);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<Book>> Create([FromBody] Book book)
    {
        db.Books.Add(book);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Book updated)
    {
        if (id != updated.Id) return BadRequest("Id mismatch");
        var exists = await db.Books.AnyAsync(b => b.Id == id);
        if (!exists) return NotFound();
        db.Books.Update(updated);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await db.Books.FindAsync(id);
        if (book is null) return NotFound();
        db.Books.Remove(book);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("categories")]
    public async Task<ActionResult<IEnumerable<Category>>> Categories()
    {
        var cats = await db.Categories.OrderBy(c => c.Id).ToListAsync();
        return Ok(cats);
    }

    [HttpGet("similar/{bookId:int}")]
    public async Task<ActionResult<IEnumerable<Book>>> Similar(int bookId)
    {
        var target = await db.Books.FindAsync(bookId);
        if (target is null) return NotFound();
        var list = await db.Books
            .Where(b => b.CategoryId == target.CategoryId && b.Id != bookId)
            .ToListAsync();
        return Ok(list);
    }
}
