using WebSitePetCare.Models;
using WebSitePetCare.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebSitePetCare.Data;

namespace WebSitePetCare.Controllers
{
    [Authorize(Roles = "Admin")]
    public class PetCareGuideController : Controller
    {
        private readonly IPetCareGuideRepository _guideRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ICommentRepository _commentRepository;
        private readonly ApplicationDbContext _dbContext;
        public PetCareGuideController(
            IPetCareGuideRepository guideRepository,
            ICategoryRepository categoryRepository,
            ICommentRepository commentRepository,
            ApplicationDbContext dbContext)
        {
            _guideRepository = guideRepository;
            _categoryRepository = categoryRepository;
            _commentRepository = commentRepository;
            _dbContext = dbContext;
        }

        public async Task<IActionResult> Index()
        {
            var guides = await _guideRepository.GetAllAsync();
            return View(guides);
        }

        public async Task<IActionResult> Add()
        {
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(PetCareGuide guide, IFormFile imageUrl)
        {
            ModelState.Remove("ImageUrl");

            if (ModelState.IsValid)
            {
                if (imageUrl != null && imageUrl.Length > 0)
                {
                    guide.ImageUrl = await SaveImage(imageUrl);
                }
                else
                {
                    guide.ImageUrl = "/images/default.png";
                }

                // Gán ngày đăng và lượt xem tại đây
                guide.CreatedAt = DateTime.Now; // hoặc guide.CreatedDate = DateTime.Now;
                guide.ViewCount = 0;

                await _guideRepository.AddAsync(guide);
                return RedirectToAction(nameof(Index));
            }

            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View(guide);
        }


        private async Task<string> SaveImage(IFormFile image)
        {
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(image.FileName);
            var savePath = Path.Combine(folderPath, uniqueFileName);

            using (var fileStream = new FileStream(savePath, FileMode.Create))
            {
                await image.CopyToAsync(fileStream);
            }

            return "/images/" + uniqueFileName;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Display(int id)
        {
            var currentGuide = await _guideRepository.GetByIdAsync(id);
            if (currentGuide == null)
                return NotFound();

            // Tăng lượt xem
            currentGuide.ViewCount = (currentGuide.ViewCount ?? 0) + 1;
            await _guideRepository.UpdateAsync(currentGuide);

            var relatedGuides = (await _guideRepository.GetAllAsync())
                .Where(g => g.Id != id && g.CategoryId == currentGuide.CategoryId)
                .OrderBy(g => Guid.NewGuid())
                .Take(5)
                .ToList();
            ViewBag.RelatedGuides = relatedGuides;

            var comments = _commentRepository.GetByGuideId(id);
            ViewBag.Comments = comments;

            // Kiểm tra trạng thái yêu thích
            bool isFavorite = false;
            if (User.Identity.IsAuthenticated)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                isFavorite = _dbContext.FavoriteGuides.Any(f => f.GuideId == id && f.UserId == userId);
            }
            ViewBag.IsFavorite = isFavorite;

            return View(currentGuide);
        }


        public async Task<IActionResult> Update(int id)
        {
            var guide = await _guideRepository.GetByIdAsync(id);
            if (guide == null)
            {
                return NotFound();
            }

            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", guide.CategoryId);
            return View(guide);
        }

        [HttpPost]
        public async Task<IActionResult> Update(int id, PetCareGuide guide, IFormFile imageUrl)
        {
            ModelState.Remove("ImageUrl");

            if (id != guide.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingGuide = await _guideRepository.GetByIdAsync(id);
                if (existingGuide == null)
                {
                    return NotFound();
                }

                if (imageUrl != null && imageUrl.Length > 0)
                {
                    guide.ImageUrl = await SaveImage(imageUrl);
                }
                else
                {
                    guide.ImageUrl = existingGuide.ImageUrl;
                }

                existingGuide.Title = guide.Title;
                existingGuide.Content = guide.Content;
                existingGuide.CategoryId = guide.CategoryId;
                existingGuide.ImageUrl = guide.ImageUrl;

                await _guideRepository.UpdateAsync(existingGuide);
                return RedirectToAction(nameof(Index));
            }

            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View(guide);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var guide = await _guideRepository.GetByIdAsync(id);
            if (guide == null)
            {
                return NotFound();
            }
            return View(guide);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _guideRepository.DeleteAsync(id);
            return RedirectToAction("Index");
        }
    }
}
