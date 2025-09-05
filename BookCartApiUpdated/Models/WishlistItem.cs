
namespace BookCart.Models;

public class WishlistItem
{
    public int Id { get; set; }
    public int WishlistId { get; set; }
    public int BookId { get; set; }
    public Book? Book { get; set; }
}
