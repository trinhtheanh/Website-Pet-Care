using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebSitePetCare.Models
{
    public class Comment
    {
        public int Id { get; set; }

        [Required]
        [StringLength(500, ErrorMessage = "Bình luận không được vượt quá 500 ký tự.")]
        public string Content { get; set; }

        public DateTime CreatedAt { get; set; }

        // Liên kết với người dùng
        public string UserId { get; set; }

        [ForeignKey("UserId")]
        public ApplicationUser User { get; set; }

        public int? ProductId { get; set; }
        public Product Product { get; set; }

        // Liên kết với hướng dẫn chăm sóc thú cưng
        public int? PetCareGuideId { get; set; }
    

        [ForeignKey("PetCareGuideId")]
        public PetCareGuide PetCareGuide { get; set; }
    }
}
