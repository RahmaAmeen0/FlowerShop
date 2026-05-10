using FlowerShop.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FlowerShop.DbContext
{
    public class FlowerDBContext : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>
    {
        public FlowerDBContext() { }

        public FlowerDBContext(DbContextOptions<FlowerDBContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Product>().Property(p => p.Price).HasColumnType("decimal(18,2)");

            builder.Entity<Order>().Property(o => o.TotalPrice).HasColumnType("decimal(18,2)");

            builder.ApplyConfigurationsFromAssembly(typeof(FlowerDBContext).Assembly);
        }

        public virtual DbSet<Cart> Carts { get; set; }
        public virtual DbSet<Message> Messages { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<Wishlist> Wishlists { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
    }
}