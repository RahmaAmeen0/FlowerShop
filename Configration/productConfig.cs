using FlowerShop.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlowerShop.Configration
{
    public class productConfig: IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasData(
                new Product { Id = 1, Name = "Beach Florist Bouquet", Price = 25.00m, Description = "Fresh beach-themed flower arrangement.", ImagePath = "beach florist.jpg", CategoryId = 1 },
                new Product { Id = 2, Name = "Bloomnation Special", Price = 30.00m, Description = "Unique floral design from Bloomnation.", ImagePath = "bloomnation.jpg", CategoryId = 1 },
                new Product { Id = 3, Name = "Cottage Rose", Price = 15.00m, Description = "Classic cottage-style pink roses.", ImagePath = "cottage rose.jpg", CategoryId = 2 },
                new Product { Id = 4, Name = "Fun Bloomnation", Price = 35.00m, Description = "Colorful and fun bouquet for all occasions.", ImagePath = "fun bloomnation.jpg", CategoryId = 1 },
                new Product { Id = 5, Name = "Lavender Rose", Price = 18.00m, Description = "Elegant lavender-colored roses.", ImagePath = "lavendor rose.jpg", CategoryId = 2 },
                new Product { Id = 6, Name = "Pink Bouquet", Price = 40.00m, Description = "Stunning large pink flower bouquet.", ImagePath = "pink bouquet.jpg", CategoryId = 1 },
                new Product { Id = 7, Name = "Pink Queen Rose", Price = 20.00m, Description = "Premium queen-sized pink roses.", ImagePath = "pink queen rose.jpg", CategoryId = 2 },
                new Product { Id = 8, Name = "Pink Roses Pack", Price = 12.00m, Description = "Freshly picked garden pink roses.", ImagePath = "pink roses.jpg", CategoryId = 2 },
                new Product { Id = 9, Name = "Red Tulipa", Price = 22.00m, Description = "Bright red tulips for a romantic touch.", ImagePath = "red tulipa.jpg", CategoryId = 3 },
                new Product { Id = 10, Name = "White Bouquet", Price = 45.00m, Description = "Pure white elegant floral arrangement.", ImagePath = "white bouquet.jpg", CategoryId = 1 },
                new Product { Id = 11, Name = "Yellow Queen Rose", Price = 20.00m, Description = "Radiant yellow queen roses.", ImagePath = "yellow queen rose.jpg", CategoryId = 2 },
                new Product { Id = 12, Name = "Yellow Tulipa", Price = 22.00m, Description = "Cheerful yellow tulips.", ImagePath = "yellow tulipa.jpg", CategoryId = 3 }
            );
        }
    }
}
