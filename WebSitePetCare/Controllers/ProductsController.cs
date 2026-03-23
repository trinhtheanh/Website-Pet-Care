using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebSitePetCare.Data;
using WebSitePetCare.Models;
using System.IO;
using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebSitePetCare.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Danh sách quản trị
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.ToListAsync();
            return View(products);
        }

        [AllowAnonymous]
        public IActionResult Store(string searchString,int? categoryFilter, string brandFilter, int? pageSize, string sortOrder)
        {
            var products = _context.Products.AsQueryable();

            // Lọc dữ liệu
            if (!string.IsNullOrEmpty(searchString))
                products = products.Where(p => p.Name.Contains(searchString));

            if (categoryFilter.HasValue)
                products = products.Where(p => p.ProductCategoryId == categoryFilter.Value);

            if (!string.IsNullOrEmpty(brandFilter))
                products = products.Where(p => p.Brand == brandFilter);

            // ⚡ Xử lý sắp xếp
            switch (sortOrder)
            {
                case "price_asc":
                    products = products.OrderBy(p => p.Price);
                    break;
                case "price_desc":
                    products = products.OrderByDescending(p => p.Price);
                    break;
                case "name_asc":
                    products = products.OrderBy(p => p.Name);
                    break;
                case "name_desc":
                    products = products.OrderByDescending(p => p.Name);
                    break;
                default:
                    products = products.OrderBy(p => p.Id); // Mặc định
                    break;
            }

            int finalPageSize = pageSize ?? 10;

            // Gửi dữ liệu về View
            ViewBag.Categories = _context.ProductCategories.ToList();
            ViewBag.Brands = _context.Products.Select(p => p.Brand).Distinct().ToList();
            ViewBag.PageSize = finalPageSize;
            ViewBag.CurrentFilter = searchString;
            ViewBag.CurrentBrand = brandFilter;
            ViewBag.CurrentCategory = categoryFilter;
            ViewBag.CurrentSort = sortOrder;

            return View(products.Take(finalPageSize).ToList());
        }


        // Tạo sản phẩm mới
        public IActionResult Create()
        {
            var categories = _context.ProductCategories.ToList();
            ViewBag.ProductCategories = new SelectList(categories, "Id", "Name");
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(Product product, IFormFile imageFile)
        {
            ModelState.Remove("ImageUrl");

            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    product.ImageUrl = await SaveImage(imageFile);
                }
                else
                {
                    product.ImageUrl = "/images/default.png";
                }

                _context.Add(product);
                await _context.SaveChangesAsync();

                // ✅ Đây là dòng chuyển hướng, phải đảm bảo không bị lỗi
                return RedirectToAction("Store");
            }

            // Nếu ModelState không hợp lệ, nó sẽ không chạy Redirect
            // mà quay lại View
            var categories = _context.ProductCategories.ToList();
            ViewBag.ProductCategories = new SelectList(categories, "Id", "Name");

            return View(product);
        }


        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products
                .Include(p => p.ProductCategory)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            // Nạp bình luận sản phẩm
            var comments = await _context.Comments
                .Include(c => c.User)
                .Where(c => c.ProductId == id)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            ViewBag.Comments = comments;

            return View(product);
        }


        // Sửa sản phẩm
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            // Nạp danh sách loại sản phẩm vào ViewBag
            var categories = await _context.ProductCategories.ToListAsync();
            ViewBag.ProductCategories = new SelectList(categories, "Id", "Name", product.ProductCategoryId);

            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Product product, IFormFile imageFile)
        {
            ModelState.Remove("ImageUrl");

            if (ModelState.IsValid)
            {
                var existing = await _context.Products.FindAsync(product.Id);

                if (existing == null)
                    return NotFound();

                if (imageFile != null && imageFile.Length > 0)
                {
                    product.ImageUrl = await SaveImage(imageFile);
                }
                else
                {
                    product.ImageUrl = existing.ImageUrl;
                }

                existing.Name = product.Name;
                existing.Price = product.Price;
                existing.Description = product.Description;
                existing.ImageUrl = product.ImageUrl;
                existing.Stock = product.Stock;

                _context.Update(existing);
                await _context.SaveChangesAsync();
                return RedirectToAction("Store");
            }

            return View(product);
        }

        // Xoá sản phẩm
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                var relatedComments = await _context.Comments
                    .Where(c => c.ProductId == id)
                    .ToListAsync();

                _context.Comments.RemoveRange(relatedComments);

                _context.Products.Remove(product);

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException ex)
                {
                    Console.WriteLine("❌ Lỗi khi xóa sản phẩm: " + ex.InnerException?.Message);
                    ModelState.AddModelError("", "Không thể xoá sản phẩm do đang được tham chiếu ở nơi khác.");
                    return View(product);
                }
            }

            return RedirectToAction("Store");
        }



        // Lưu ảnh
        private async Task<string> SaveImage(IFormFile imageFile)
        {
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products");
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
            var savePath = Path.Combine(folderPath, uniqueFileName);

            using (var fileStream = new FileStream(savePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }

            return "/images/products/" + uniqueFileName;
        }
    }
}
