using Microsoft.AspNetCore.Identity;

namespace FlowerShop.Models
{
    public class ApplicationUser : IdentityUser<int>
    {
        public virtual ICollection<Cart> Carts { get; set; }
        public virtual ICollection<Wishlist> Wishlists { get; set; }
        public virtual ICollection<Order> Orders { get; set; }
        public virtual ICollection<Message> Messages { get; set; }
    }
}
