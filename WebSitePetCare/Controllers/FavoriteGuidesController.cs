using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebSitePetCare.Data;
using WebSitePetCare.Models;

namespace WebSitePetCare.Controllers
{
    [Authorize]
    public class FavoriteGuidesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public FavoriteGuidesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpPost]
        public async Task<IActionResult> ToggleFavorite(int guideId)
        {
            var userId = _userManager.GetUserId(User);

            var existing = await _context.FavoriteGuides
                .FirstOrDefaultAsync(f => f.UserId == userId && f.GuideId == guideId);

            if (existing != null)
            {
                _context.FavoriteGuides.Remove(existing);
            }
            else
            {
                var favorite = new FavoriteGuide
                {
                    UserId = userId,
                    GuideId = guideId
                };
                _context.FavoriteGuides.Add(favorite);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Display", "PetCareGuide", new { id = guideId });
        }

        public async Task<IActionResult> MyFavorites()
        {
            var userId = _userManager.GetUserId(User);
            var favorites = await _context.FavoriteGuides
                .Include(f => f.Guide)
                .Where(f => f.UserId == userId)
                .ToListAsync();

            return View(favorites);
        }
    }
}
