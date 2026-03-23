using WebSitePetCare.Models;

namespace WebSitePetCare.Repositories
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllAsync(); // Lấy tất cả danh mục
        Task<Category?> GetByIdAsync(int id); // Lấy danh mục theo ID
        Task AddAsync(Category category); // Thêm danh mục mới
        Task UpdateAsync(Category category); // Cập nhật danh mục
        Task DeleteAsync(int id); // Xóa danh mục
    }
}
