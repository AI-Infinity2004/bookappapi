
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
public class CartController(AppDbContext db) : ControllerBase
{
    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

    [HttpGet]
    public async Task<ActionResult<Cart>> Get()
    {
        var userId = GetUserId();
        var cart = await db.Carts
            .Include(c => c.Items)
            .ThenInclude(i => i.Book)
            .FirstOrDefaultAsync(c => c.UserId == userId);
        if (cart is null)
        {
            cart = new Cart { UserId = userId };
            db.Carts.Add(cart);
            await db.SaveChangesAsync();
        }
        return Ok(cart);
    }

    public record AddItemRequest(int BookId, int Quantity);

    [HttpPost("items")]
    public async Task<IActionResult> AddItem([FromBody] AddItemRequest request)
    {
        var userId = GetUserId();
        var cart = await db.Carts.Include(c => c.Items).FirstOrDefaultAsync(c => c.UserId == userId) 
                   ?? new Cart { UserId = userId };
        if (cart.Id == 0) db.Carts.Add(cart);

        var item = cart.Items.FirstOrDefault(i => i.BookId == request.BookId);
        if (item is null)
        {
            cart.Items.Add(new CartItem { BookId = request.BookId, Quantity = request.Quantity });
        }
        else
        {
            item.Quantity += request.Quantity;
        }

        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPut("items/{bookId:int}")]
    public async Task<IActionResult> UpdateItem(int bookId, [FromBody] int quantity)
    {
        var userId = GetUserId();
        var cart = await db.Carts.Include(c => c.Items).FirstOrDefaultAsync(c => c.UserId == userId);
        if (cart is null) return NotFound();

        var item = cart.Items.FirstOrDefault(i => i.BookId == bookId);
        if (item is null) return NotFound();

        item.Quantity = quantity;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("items/{bookId:int}")]
    public async Task<IActionResult> RemoveItem(int bookId)
    {
        var userId = GetUserId();
        var cart = await db.Carts.Include(c => c.Items).FirstOrDefaultAsync(c => c.UserId == userId);
        if (cart is null) return NotFound();
        var item = cart.Items.FirstOrDefault(i => i.BookId == bookId);
        if (item is null) return NotFound();
        db.CartItems.Remove(item);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
