using System.ComponentModel.DataAnnotations;

namespace WebSitePetCare.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; } = string.Empty; // Tên danh mục (VD: Dinh dưỡng, Vệ sinh, Huấn luyện)

        public string? Description { get; set; } // Mô tả danh mục

        public List<PetCareGuide>? PetCareGuides { get; set; } // Liên kết với bài viết hướng dẫn
    }
}
