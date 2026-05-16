using Microsoft.EntityFrameworkCore;
using ASPCRUDAssignment.Models;

namespace ASPCRUDAssignment.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Order> Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed sample data
            modelBuilder.Entity<Order>().HasData(
                new Order
                {
                    Id = 1,
                    CustomerName = "Alice Johnson",
                    ProductName = "Wireless Headphones",
                    Quantity = 2,
                    Price = 79.99m,
                    OrderDate = new DateTime(2025, 1, 10)
                },
                new Order
                {
                    Id = 2,
                    CustomerName = "Bob Smith",
                    ProductName = "Mechanical Keyboard",
                    Quantity = 1,
                    Price = 149.99m,
                    OrderDate = new DateTime(2025, 1, 15)
                },
                new Order
                {
                    Id = 3,
                    CustomerName = "Carol White",
                    ProductName = "USB-C Hub",
                    Quantity = 3,
                    Price = 39.99m,
                    OrderDate = new DateTime(2025, 2, 3)
                }
            );
        }
    }
}
