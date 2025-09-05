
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
public class OrdersController(AppDbContext db) : ControllerBase
{
    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

    [HttpPost]
    public async Task<ActionResult<Order>> PlaceOrder()
    {
        var userId = GetUserId();
        var cart = await db.Carts.Include(c => c.Items).ThenInclude(i => i.Book).FirstOrDefaultAsync(c => c.UserId == userId);
        if (cart is null || !cart.Items.Any()) return BadRequest("Cart is empty");

        var order = new Order { UserId = userId };
        foreach (var item in cart.Items)
        {
            order.Items.Add(new OrderItem
            {
                BookId = item.BookId,
                Quantity = item.Quantity,
                UnitPrice = item.Book?.Price ?? 0
            });
        }
        order.Total = order.Items.Sum(i => i.UnitPrice * i.Quantity);
        db.Orders.Add(order);

        // clear cart
        db.CartItems.RemoveRange(cart.Items);
        await db.SaveChangesAsync();
        return Ok(order);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Order>>> MyOrders()
    {
        var userId = GetUserId();
        var orders = await db.Orders
            .Where(o => o.UserId == userId)
            .Include(o => o.Items)
            .ThenInclude(oi => oi.Book)
            .OrderByDescending(o => o.PlacedAt)
            .ToListAsync();
        return Ok(orders);
    }
}
