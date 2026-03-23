using WebSitePetCare.Models;
namespace WebSitePetCare.Models
{
    public class PetCareGuide
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public string? ImageUrl { get; set; } // Thêm thuộc tính này
        public DateTime? CreatedDate { get; set; }
        public int? ViewCount { get; set; }

    }
}