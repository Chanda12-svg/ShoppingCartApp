using Microsoft.EntityFrameworkCore;

namespace ShoppingCartApp.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed sample data with real, high-quality Unsplash images
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Gaming Laptop",
                    Description = "High-performance laptop for gaming and work.",
                    Price = 999.99m,
                    Category = "Electronics",
                    StockQuantity = 10,
                    ImageUrl = "https://images.unsplash.com/photo-1496181133206-80ce9b88a853?ixlib=rb-4.0.3&auto=format&fit=crop&w=500&q=80"
                },
                new Product
                {
                    Id = 2,
                    Name = "Wireless Mouse",
                    Description = "Ergonomic wireless mouse with long battery life.",
                    Price = 29.99m,
                    Category = "Electronics",
                    StockQuantity = 50,
                    ImageUrl = "https://images.unsplash.com/photo-1527864550417-7fd91fc51a46?ixlib=rb-4.0.3&auto=format&fit=crop&w=500&q=80"
                },
                new Product
                {
                    Id = 3,
                    Name = "Mechanical Keyboard",
                    Description = "RGB mechanical keyboard with tactile switches.",
                    Price = 89.99m,
                    Category = "Electronics",
                    StockQuantity = 30,
                    // FIXED IMAGE LINK HERE:
                    ImageUrl = "https://images.unsplash.com/photo-1595225476474-87563907a212?ixlib=rb-4.0.3&auto=format&fit=crop&w=500&q=80"
                }
            );
        }
    }
}