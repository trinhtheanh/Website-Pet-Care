using Microsoft.EntityFrameworkCore;
using WebSitePetCare.Data;
using WebSitePetCare.Models;

namespace WebSitePetCare.Repositories
{
    public class EFPetCareGuideRepository : IPetCareGuideRepository
    {
        private readonly ApplicationDbContext _context;

        public EFPetCareGuideRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Lấy tất cả bài hướng dẫn (kèm thông tin danh mục)
        public async Task<IEnumerable<PetCareGuide>> GetAllAsync()
        {
            return await _context.PetCareGuides
                .Include(p => p.Category) // Include thông tin về danh mục
                .ToListAsync();
        }

        // Lấy bài hướng dẫn theo ID (kèm thông tin danh mục)
        public async Task<PetCareGuide?> GetByIdAsync(int id)
        {
            return await _context.PetCareGuides
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        // Thêm bài hướng dẫn mới
        public async Task AddAsync(PetCareGuide petCareGuide)
        {
            // Check if the CategoryId exists in the Categories table
            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == petCareGuide.CategoryId);
            if (!categoryExists)
            {
                throw new Exception("Invalid CategoryId. The specified category does not exist.");
            }

            _context.PetCareGuides.Add(petCareGuide);
            await _context.SaveChangesAsync();
        }

        // Cập nhật bài hướng dẫn
        public async Task UpdateAsync(PetCareGuide petCareGuide)
        {
            _context.PetCareGuides.Update(petCareGuide);
            await _context.SaveChangesAsync();
        }

        // Xóa bài hướng dẫn
        public async Task DeleteAsync(int id)
        {
            var petCareGuide = await _context.PetCareGuides.FindAsync(id);
            if (petCareGuide == null)
            {
                throw new Exception("Pet Care Guide not found!");
            }

            var relatedComments = await _context.Comments
                .Where(c => c.PetCareGuideId == id) 
                .ToListAsync();

            _context.Comments.RemoveRange(relatedComments);

            _context.PetCareGuides.Remove(petCareGuide);

            await _context.SaveChangesAsync();
        }
    }
}
