using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using WebSitePetCare.Models;
using WebSitePetCare.Data;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace WebSitePetCare.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const string CART_KEY = "cart";

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var cart = GetCart();
            ViewBag.CartTotal = cart.Sum(item => item.TotalPrice);
            return View(cart);
        }

        public IActionResult Success()
        {
            return View();
        }

        public IActionResult AddToCart(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();

            var cart = GetCart();
            var cartItem = cart.FirstOrDefault(x => x.ProductId == id);

            if (cartItem != null)
            {
                cartItem.Quantity++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    ImageUrl = product.ImageUrl,
                    Price = product.Price,
                    Quantity = 1
                });
            }

            SaveCart(cart);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UpdateQuantity(int id, int quantity)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductId == id);
            if (item != null)
            {
                item.Quantity = quantity;
                if (quantity <= 0)
                    cart.Remove(item);
            }

            SaveCart(cart);
            return Ok();
        }

        public IActionResult Remove(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(p => p.ProductId == id);
            if (item != null)
                cart.Remove(item);

            SaveCart(cart);
            return RedirectToAction("Index");
        }

        private List<CartItem> GetCart()
        {
            var session = HttpContext.Session;
            var json = session.GetString(CART_KEY);
            if (string.IsNullOrEmpty(json))
                return new List<CartItem>();
            return JsonConvert.DeserializeObject<List<CartItem>>(json);
        }

        private void SaveCart(List<CartItem> cart)
        {
            var session = HttpContext.Session;
            var json = JsonConvert.SerializeObject(cart);
            session.SetString(CART_KEY, json);
        }

        // GET: Hiển thị form thanh toán
        [HttpGet]
        public IActionResult Checkout()
        {
            var cart = GetCart();
            if (!cart.Any()) return RedirectToAction("Index");
            return View(new OrderViewModel());
        }

        // POST: Xử lý thanh toán
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Checkout(OrderViewModel model)
        {
            var cart = GetCart();
            if (!cart.Any()) return RedirectToAction("Index");

            if (!ModelState.IsValid)
                return View(model);

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var order = new Order
            {
                OrderDate = DateTime.Now,
                CustomerName = model.CustomerName,
                Phone = model.Phone,
                Address = model.Address,
                Note = model.Note,
                PaymentMethod = model.PaymentMethod,
                UserId = userId,
                Province = model.Province,
                District = model.District,
                Ward = model.Ward,
                Items = cart.Select(c => new OrderItem
                {
                    ProductId = c.ProductId,
                    Quantity = c.Quantity,
                    Price = c.Price
                }).ToList()
            };

            _context.Orders.Add(order);
            _context.SaveChanges();

            SaveCart(new List<CartItem>());

            TempData["SuccessMessage"] = $"Thanh toán thành công! Đơn hàng #{order.Id}";
            return RedirectToAction("Success");
        }
    }
}
