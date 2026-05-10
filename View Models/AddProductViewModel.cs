using System.ComponentModel.DataAnnotations;

namespace FlowerShop.View_Models
{
    public class AddProductViewModel
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } 

        [Required]
        public decimal Price { get; set; }

        [Required, MaxLength(500)]
        public string Details { get; set; } 

        public IFormFile Image { get; set; }
    }
}
