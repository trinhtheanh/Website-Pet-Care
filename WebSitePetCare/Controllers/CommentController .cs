using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using WebSitePetCare.Models;
using WebSitePetCare.Repositories;

namespace WebSitePetCare.Controllers
{
    [Authorize]
    public class CommentController : Controller
    {
        private readonly ICommentRepository _commentRepository;
        private readonly UserManager<ApplicationUser> _userManager;

        public CommentController(ICommentRepository commentRepository, UserManager<ApplicationUser> userManager)
        {
            _commentRepository = commentRepository;
            _userManager = userManager;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int guideId, string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                TempData["CommentError"] = "Nội dung không được để trống.";
                return RedirectToAction("Display", "PetCareGuide", new { id = guideId });
            }

            var userId = _userManager.GetUserId(User);

            var comment = new Comment
            {
                Content = content,
                CreatedAt = DateTime.Now,
                UserId = userId,
                PetCareGuideId = guideId
            };

            _commentRepository.Add(comment);
            _commentRepository.Save();

            return RedirectToAction("Display", "PetCareGuide", new { id = guideId });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddProduct(int productId, string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                TempData["CommentError"] = "Nội dung không được để trống.";
                return RedirectToAction("Details", "Products", new { id = productId });
            }

            var userId = _userManager.GetUserId(User);

            var comment = new Comment
            {
                Content = content,
                CreatedAt = DateTime.Now,
                UserId = userId,
                ProductId = productId
            };

            _commentRepository.Add(comment);
            _commentRepository.Save();

            return RedirectToAction("Details", "Products", new { id = productId });
        }
        public IActionResult Manage()
        {
            var comments = _commentRepository.GetAll(); // Lấy tất cả bình luận
            return View(comments);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var comment = _commentRepository.GetById(id);
            if (comment != null)
            {
                _commentRepository.Delete(comment);
                _commentRepository.Save();
            }
            return RedirectToAction("Manage");
        }

    }
}
        