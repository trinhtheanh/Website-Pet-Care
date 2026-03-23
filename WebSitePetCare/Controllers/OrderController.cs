using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebSitePetCare.Data;
using WebSitePetCare.Models;

namespace WebSitePetCare.Controllers.Admin
{
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Orders
        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders
                .Include(o => o.Items)
                .ThenInclude(oi => oi.Product)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        // GET: Admin/Orders/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Items)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();

            return View(order);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
        public IActionResult RevenueReport(int? month, int? year)
        {
            var now = DateTime.Now;
            int selectedMonth = month ?? now.Month;
            int selectedYear = year ?? now.Year;

            // Lấy danh sách năm có đơn hàng
            var orderYears = _context.Orders
     .Select(o => o.OrderDate.Year)
     .Distinct()
     .ToList();

            int minYear = 2020;
            int maxYear = DateTime.Now.Year;
            var years = Enumerable.Range(minYear, maxYear - minYear + 1)
                .Union(orderYears)
                .OrderByDescending(y => y)
                .ToList();


            // Lọc đơn hàng theo tháng/năm
            var orders = _context.Orders
    .Include(o => o.Items)
    .Where(o => o.OrderDate.Month == selectedMonth && o.OrderDate.Year == selectedYear)
    .ToList();


            decimal totalRevenue = orders.Sum(o => o.Items != null
        ? o.Items.Sum(i => i.Price * i.Quantity)
        : 0);


            var model = new RevenueReportViewModel
            {
                Year = selectedYear,
                Month = selectedMonth,
                TotalRevenue = totalRevenue,
                Orders = orders,
                AvailableYears = years
            };

            return View(model);
        }
    }

}

