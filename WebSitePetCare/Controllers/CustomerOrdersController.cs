using Microsoft.AspNetCore.Mvc;
using WebSitePetCare.Data;  
using Microsoft.AspNetCore.Identity;
using WebSitePetCare.Models;
using Microsoft.EntityFrameworkCore;

namespace WebSitePetCare.Controllers
{
    public class CustomerOrdersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CustomerOrdersController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> MyOrders()
        {
            var userId = _userManager.GetUserId(User);

            var orders = _context.Orders
                .Where(o => o.UserId == userId)
                .ToList();

            return View(orders);
        }
        public async Task<IActionResult> Details(int id)
        {
            var currentUserId = _userManager.GetUserId(User);

            var order = await _context.Orders
                .Include(o => o.Items)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == currentUserId);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }


    }
}
