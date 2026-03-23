using WebSitePetCare.Models;

namespace WebSitePetCare.Repositories
{
    public interface IPetCareGuideRepository
    {
        Task<IEnumerable<PetCareGuide>> GetAllAsync(); // Lấy tất cả hướng dẫn chăm sóc
        Task<PetCareGuide?> GetByIdAsync(int id); // Lấy bài hướng dẫn theo ID
        Task AddAsync(PetCareGuide petCareGuide); // Thêm bài hướng dẫn mới
        Task UpdateAsync(PetCareGuide petCareGuide); // Cập nhật bài hướng dẫn
        Task DeleteAsync(int id); // Xóa bài hướng dẫn
    }
}
