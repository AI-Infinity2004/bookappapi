
using BookCart.Data;
using BookCart.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BookCart.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WishlistController(AppDbContext db) : ControllerBase
{
    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

    [HttpGet]
    public async Task<ActionResult<Wishlist>> Get()
    {
        var userId = GetUserId();
        var list = await db.Wishlists.Include(w => w.Items).ThenInclude(i => i.Book).FirstOrDefaultAsync(w => w.UserId == userId);
        if (list is null)
        {
            list = new Wishlist { UserId = userId };
            db.Wishlists.Add(list);
            await db.SaveChangesAsync();
        }
        return Ok(list);
    }

    [HttpPost("{bookId:int}")]
    public async Task<IActionResult> Add(int bookId)
    {
        var userId = GetUserId();
        var list = await db.Wishlists.Include(w => w.Items).FirstOrDefaultAsync(w => w.UserId == userId) 
                   ?? new Wishlist { UserId = userId };
        if (list.Id == 0) db.Wishlists.Add(list);

        if (!list.Items.Any(i => i.BookId == bookId))
            list.Items.Add(new WishlistItem { BookId = bookId });

        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{bookId:int}")]
    public async Task<IActionResult> Remove(int bookId)
    {
        var userId = GetUserId();
        var list = await db.Wishlists.Include(w => w.Items).FirstOrDefaultAsync(w => w.UserId == userId);
        if (list is null) return NotFound();
        var item = list.Items.FirstOrDefault(i => i.BookId == bookId);
        if (item is null) return NotFound();
        db.WishlistItems.Remove(item);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
