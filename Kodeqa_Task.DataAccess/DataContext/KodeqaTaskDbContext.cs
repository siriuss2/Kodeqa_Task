namespace Kodeqa_Task.DataAccess.DataContext
{
    using Kodeqa_Task.DomainModels.Models;
    using Microsoft.EntityFrameworkCore;
    public class KodeqaTaskDbContext : DbContext
    {

        public KodeqaTaskDbContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<Product> Products { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //modelBuilder.Entity<Product>().HasData(
            //     new Product
            //     {
            //         Id = Guid.NewGuid(),
            //         Name = "Wireless Mouse",
            //         Description = "Smooth and ergonomic.",
            //         Quantity = 15
            //     },
            //     new Product
            //     {
            //         Id = Guid.NewGuid(),
            //         Name = "Gaming Keyboard",
            //         Description = "RGB mechanical keys.",
            //         Quantity = 8
            //     },
            //     new Product
            //     {
            //         Id = Guid.NewGuid(),
            //         Name = "Bluetooth Speaker",
            //         Description = "Compact and powerful.",
            //         Quantity = 20
            //     },
            //     new Product
            //     {
            //         Id = Guid.NewGuid(),
            //         Name = "USB-C Charger",
            //         Description = "Fast 30W charging.",
            //         Quantity = 30
            //     }
            // );
        }

    }
}
