using System.ComponentModel.DataAnnotations;

namespace FlowerShop.View_Models
{
    public class CheckoutViewModel
    {
        [Required] 
        public string Name { get; set; }
        [Required] 
        public string Number { get; set; }
        [Required, EmailAddress] 
        public string Email { get; set; }
        [Required] 
        public string Method { get; set; }
        [Required] 
        public string Flat { get; set; }
        [Required] 
        public string Street { get; set; }
        [Required] 
        public string City { get; set; }
        [Required] 
        public string Country { get; set; }
        [Required] 
        public string PinCode { get; set; }
    }
}
