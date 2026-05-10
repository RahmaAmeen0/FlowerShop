using FlowerShop.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace FlowerShop.Configration
{
    public class CategoryConfig : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasData(
                  new Category { Id = 1, Name = "Bouquets" },
                  new Category { Id = 2, Name = "Roses" },
                  new Category { Id = 3, Name = "Tulips" }
                  );
        }
    }
}
