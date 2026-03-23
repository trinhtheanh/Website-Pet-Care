using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebSitePetCare.Data;
using WebSitePetCare.Models;
[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;

    public DashboardController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var totalProducts = _context.Products.Count();
        var totalGuides = _context.PetCareGuides.Count();
        var totalCustomers = _context.Users.Count();
        var totalOrders = _context.Orders.Count();
        var totalOrderedProducts = _context.OrderItems.Sum(oi => oi.Quantity);

        // Tính doanh thu
        var totalRevenue = _context.OrderItems.Sum(oi => oi.Quantity * oi.Price);

        var viewModel = new DashboardViewModel
        {
            TotalProducts = totalProducts,
            TotalGuides = totalGuides,
            TotalCustomers = totalCustomers,
            TotalOrders = totalOrders,
            TotalOrderedProducts = totalOrderedProducts,
            TotalRevenue = totalRevenue // Thêm tổng doanh thu
        };

        return View(viewModel);
    }
}







