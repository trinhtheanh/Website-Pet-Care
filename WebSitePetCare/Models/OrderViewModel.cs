using System.ComponentModel.DataAnnotations;

namespace WebSitePetCare.Models
{
    public class OrderViewModel
    {
        [Required]
        public string CustomerName { get; set; }

        [Required]
        public string Phone { get; set; }

        [Required]
        public string Address { get; set; }

        public string Note { get; set; }

        [Required]
        public string PaymentMethod { get; set; }

        public string Province { get; set; }
        public string District { get; set; }
        public string Ward { get; set; }
    }

}
