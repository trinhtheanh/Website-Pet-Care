using System.ComponentModel.DataAnnotations;
using WebSitePetCare.Models;

namespace WebSitePetCare.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; }

        [Required]
        public string Phone { get; set; }

        [Required]
        public string Address { get; set; }

        public string Note { get; set; }

        [Required]
        public string PaymentMethod { get; set; }

        public string UserId { get; set; }

        public List<OrderItem> Items { get; set; }
        public string? Province { get; set; }
        public string? District { get; set; }
        public string? Ward { get; set; }
    }
}


