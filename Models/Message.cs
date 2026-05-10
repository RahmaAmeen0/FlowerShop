using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlowerShop.Models
{
    public class Message
    {
        public int Id { get; set; }

        [MaxLength(100)]
        public string Name { get; set; }
        [MaxLength(100)]
        public string Email { get; set; }
        [MaxLength(12)]
        public string Number { get; set; }
        [MaxLength(500)]
        public string MessageText { get; set; }

        [ForeignKey("UserId")]
        public int? UserId { get; set; }
        public virtual ApplicationUser User { get; set; }
    }
}
