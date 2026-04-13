using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using text.Data;
using text.Models;

namespace Web_thử_nghiệm.Controllers
{
    
        // GET: Products
        public class ProductsController : Controller
        {
            private readonly ApplicationDbContext _context;

            public ProductsController(ApplicationDbContext context)
            {
                _context = context;
            }

        // GET: Products
        public IActionResult Index(
            string? keyword,
            string? category,
            int? priceRange)
        {
            var query = _context.Products.AsQueryable();

            // 🔍 Search theo tên
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(p =>
                    p.Name.Contains(keyword)); 
            }

            // 🏷 Lọc theo Category
            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(p =>
                    p.Category == category);
            }

            // 💰 Lọc theo giá
            if (priceRange.HasValue)
            {
                query = priceRange switch
                {
                    1 => query.Where(p => p.Price < 250000),
                    2 => query.Where(p => p.Price >= 250000 && p.Price <= 350000),
                    3 => query.Where(p => p.Price > 350000),
                    _ => query
                };
            }

            var products = query.ToList();
            return View(products);
        }

        

        // ============================
        // CHECK PRODUCT EXIST
        // ============================
        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.Id == id);
        }

        // GET: Products/Details/5
        public IActionResult Details(int id)
            {
                var product = _context.Products.FirstOrDefault(p => p.Id == id);

                if (product == null)
                {
                    return NotFound();
                }

                return View(product);
            }

        // ============================
        // CATEGORY LIST
        // ============================
        private List<SelectListItem> GetCategories()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Value = "Ferrari", Text = "Ferrari" },
                new SelectListItem { Value = "Lamborghini", Text = "Lamborghini" },
                new SelectListItem { Value = "Porsche", Text = "Porsche" },
                new SelectListItem { Value = "Bugatti", Text = "Bugatti" }
            };
        }

    }
}
