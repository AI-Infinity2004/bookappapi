
using BookCart.Models;
using Microsoft.EntityFrameworkCore;

namespace BookCart.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Wishlist> Wishlists => Set<Wishlist>();
    public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
        modelBuilder.Entity<CartItem>().HasIndex(ci => new { ci.CartId, ci.BookId }).IsUnique();
        modelBuilder.Entity<WishlistItem>().HasIndex(wi => new { wi.WishlistId, wi.BookId }).IsUnique();
        modelBuilder.Entity<OrderItem>().HasOne(oi => oi.Book).WithMany().HasForeignKey(oi => oi.BookId);

        // Seed minimal category list
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Fiction" },
            new Category { Id = 2, Name = "Non-Fiction" },
            new Category { Id = 3, Name = "Science" },
            new Category { Id = 4, Name = "History" }
        );
    }
}

public static class DataSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (!db.Users.Any())
        {
            db.Users.Add(new User { Id = 1, Name = "Admin", Email = "admin@bookcart.test", PasswordHash = PasswordHasher.Hash("admin123"), Role = "Admin" });
            db.Users.Add(new User { Id = 2, Name = "Alice", Email = "alice@test.com", PasswordHash = PasswordHasher.Hash("alice123"), Role = "Customer" });
        }

        if (!db.Books.Any())
        {
            db.Books.AddRange(
                new Book { Id = 1, Title = "The Time Machine", Author = "H. G. Wells", CategoryId = 1, Price = 199, CoverUrl = "" },
                new Book { Id = 2, Title = "Sapiens", Author = "Yuval Noah Harari", CategoryId = 2, Price = 499, CoverUrl = "" },
                new Book { Id = 3, Title = "A Brief History of Time", Author = "Stephen Hawking", CategoryId = 3, Price = 399, CoverUrl = "" }
            );
        }

        if (!db.Carts.Any())
        {
            db.Carts.Add(new Cart { Id = 1, UserId = 2, CreatedAt = DateTime.UtcNow });
        }
        if (!db.Wishlists.Any())
        {
            db.Wishlists.Add(new Wishlist { Id = 1, UserId = 2, CreatedAt = DateTime.UtcNow });
        }

        db.SaveChanges();
    }
}
