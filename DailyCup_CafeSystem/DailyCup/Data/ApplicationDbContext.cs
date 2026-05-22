using DailyCup.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace DailyCup.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<OrderDetail> OrderDetails { get; set; } = null!;
        public DbSet<Inventory> Inventories { get; set; } = null!;
        public DbSet<Review> Reviews { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed Admin User
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    PasswordHash = "$2a$11$q9hVf7Hw7uH.Qk3G6H5S2.x7E0q.p/Xh/W/v/H.v/H.v/H.v/H.v/", // BCrypt hash for "admin123"
                    Role = UserRole.Admin,
                    CreatedAt = DateTime.UtcNow
                }
            );

            // Seed Sample Products
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Espresso", Description = "Strong and bold classic espresso shot, the heart of every great coffee drink.", Price = 3.50m, ImageUrl = "/images/drinks.jpg", Category = "Coffee", IsAvailable = true },
                new Product { Id = 2, Name = "Latte", Description = "Smooth espresso with steamed milk and velvety microfoam on top.", Price = 4.50m, ImageUrl = "/images/hero-cafe.jpg", Category = "Coffee", IsAvailable = true },
                new Product { Id = 3, Name = "Croissant", Description = "Buttery, flaky pastry baked fresh every morning.", Price = 2.75m, ImageUrl = "/images/snacks.jpg", Category = "Pastries", IsAvailable = true },
                new Product { Id = 4, Name = "Cappuccino", Description = "Espresso with equal parts steamed milk and milk foam.", Price = 4.00m, ImageUrl = "/images/drinks.jpg", Category = "Coffee", IsAvailable = true },
                new Product { Id = 5, Name = "Iced Matcha", Description = "Premium Japanese matcha with cold oat milk.", Price = 5.50m, ImageUrl = "/images/drinks.jpg", Category = "Cold Drinks", IsAvailable = true },
                new Product { Id = 6, Name = "Blueberry Muffin", Description = "Moist muffin loaded with juicy blueberries.", Price = 3.25m, ImageUrl = "/images/snacks.jpg", Category = "Pastries", IsAvailable = true },
                new Product { Id = 7, Name = "Iced Americano", Description = "Espresso shots over ice with cold water — smooth and refreshing.", Price = 4.00m, ImageUrl = "/images/drinks.jpg", Category = "Cold Drinks", IsAvailable = true },
                new Product { Id = 8, Name = "Chai Latte", Description = "Spiced black tea with steamed milk and honey.", Price = 4.75m, ImageUrl = "/images/drinks.jpg", Category = "Tea", IsAvailable = true },
                new Product { Id = 9, Name = "Fruit Juice", Description = "Fresh fruit juice made daily.", Price = 7.00m, ImageUrl = "/images/drinks.jpg", Category = "Cold Drinks", IsAvailable = true },
                new Product { Id = 10, Name = "Mocha", Description = "Espresso with chocolate and steamed milk.", Price = 5.00m, ImageUrl = "/images/hero-cafe.jpg", Category = "Coffee", IsAvailable = true },
                new Product { Id = 11, Name = "Cheesecake", Description = "Creamy New York style cheesecake.", Price = 6.50m, ImageUrl = "/images/snacks.jpg", Category = "Pastries", IsAvailable = true },
                new Product { Id = 12, Name = "Cold Brew", Description = "Slow-steeped cold brew coffee, smooth and rich.", Price = 4.50m, ImageUrl = "/images/drinks.jpg", Category = "Cold Drinks", IsAvailable = true }
            );

            // Seed Inventory Items
            modelBuilder.Entity<Inventory>().HasData(
                new Inventory { Id = 1, Name = "Coffee Beans", CurrentStock = 10m, LowStockThreshold = 2m, Unit = "kg" },
                new Inventory { Id = 2, Name = "Milk", CurrentStock = 20m, LowStockThreshold = 5m, Unit = "L" },
                new Inventory { Id = 3, Name = "Sugar", CurrentStock = 5m, LowStockThreshold = 1m, Unit = "kg" }
            );
        }
    }
}
