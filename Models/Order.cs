using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlowerShop.Models
{
    public class Order
    {
        public int Id { get; set; }

        [MaxLength(100)]
        public string Name { get; set; }
        [MaxLength(12)]
        public string Number { get; set; }
        [MaxLength(100)]
        public string Email { get; set; }
        [MaxLength(50)]
        public string Method { get; set; }
        [MaxLength(500)]
        public string Address { get; set; }
        [MaxLength(1000)]
        public string TotalProducts { get; set; }
        public decimal TotalPrice { get; set; }
        [MaxLength(50)]
        public string PlacedOn { get; set; }
        [MaxLength(20)]
        public string PaymentStatus { get; set; }

        [ForeignKey("UserId")]
        public int UserId { get; set; }
        public virtual ApplicationUser User { get; set; }
    }
}
