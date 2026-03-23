using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System.Collections.Generic;
using WebSitePetCare.Repositories;
using WebSitePetCare.Models;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebSitePetCare.Data;

namespace WebSitePetCare.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IPetCareGuideRepository _guideRepository;
        private readonly ApplicationDbContext _context;
        public HomeController(ILogger<HomeController> logger, IPetCareGuideRepository guideRepository, ApplicationDbContext context)
        {
            _logger = logger;
            _guideRepository = guideRepository;
            _context = context;
        }


        public async Task<IActionResult> Index(string searchString, int? pageSize)
        {
            var guides = await _guideRepository.GetAllAsync();

            if (!string.IsNullOrEmpty(searchString))
            {
                guides = guides
                    .Where(g => g.Title.Contains(searchString, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            var sizeOptions = new List<SelectListItem>
        {
            new SelectListItem("10", "10"),
            new SelectListItem("15", "15"),
            new SelectListItem("20", "20"),
            new SelectListItem("25", "25"),
            new SelectListItem("30", "30"),
            new SelectListItem("50", "50")
        };
            ViewBag.SizeOptions = sizeOptions;

            int actualSize = pageSize ?? 10;
            ViewBag.PageSize = actualSize;

            // Lấy 3 bài viết gợi ý ngẫu nhiên
            var suggestedGuides = _context.PetCareGuides
                .OrderBy(x => Guid.NewGuid())
                .Take(3)
                .ToList();
            ViewBag.SuggestedGuides = suggestedGuides;

            ViewBag.CurrentFilter = searchString;

            // Lấy 6 sản phẩm ngẫu nhiên
            var randomProducts = _context.Products
                    .OrderBy(x => Guid.NewGuid())
                    .Take(6) // Lấy 6 sản phẩm ngẫu nhiên
                    .ToList();

            ViewBag.RandomProducts = randomProducts;
            return View(guides.Take(actualSize).ToList());
        }


        public IActionResult About()
        {
            return View();
        }
        public IActionResult Terms()
        {
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public IActionResult ShippingPolicy() => View();
        public IActionResult AuthenticProducts() => View();
        public IActionResult PaymentMethods() => View();
        public IActionResult Support() => View();


    }
}
