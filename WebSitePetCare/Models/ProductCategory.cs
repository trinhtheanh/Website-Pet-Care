using System.ComponentModel.DataAnnotations;

namespace WebSitePetCare.Models
{
    public class ProductCategory
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên loại sản phẩm là bắt buộc")]
        public string Name { get; set; }
    }

}
