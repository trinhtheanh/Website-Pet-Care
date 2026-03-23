using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebSitePetCare.Data;

namespace WebSitePetCare.Controllers
{
    public class StoreController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StoreController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Store()
        {
            var products = await _context.Products
                .Include(p => p.ProductCategory)
                .ToListAsync();
            return View(products);
        }

    }
}
