using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using text.Data;
using text.Models;
using Microsoft.AspNetCore.Authorization;

namespace text.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ============================================================
        // INDEX - Danh sách sản phẩm (Trang chính của Admin)
        // ============================================================
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.ToListAsync();
            // Vì thư mục View của bạn tên là "Main" nên ta trỏ thẳng vào đó
            return View("~/Areas/Admin/Views/Main/Index.cshtml", products);
        }

        // ============================================================
        // CREATE - Thêm xe mới
        // ============================================================
        public IActionResult Create()
        {
            return View("~/Areas/Admin/Views/Main/Create.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Add(product);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Thêm xe Ferrari mới thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View("~/Areas/Admin/Views/Main/Create.cshtml", product);
        }

        // ============================================================
        // EDIT - Chỉnh sửa thông tin xe
        // ============================================================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            return View("~/Areas/Admin/Views/Main/Edit.cshtml", product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            if (id != product.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(product);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Cập nhật thông tin xe thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View("~/Areas/Admin/Views/Main/Edit.cshtml", product);
        }

        // ============================================================
        // DELETE - Xóa xe khỏi hệ thống
        // ============================================================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products
                .FirstOrDefaultAsync(m => m.Id == id);

            if (product == null) return NotFound();

            return View("~/Areas/Admin/Views/Main/Delete.cshtml", product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Đã xóa xe khỏi hệ thống!";
            }
            return RedirectToAction(nameof(Index));
        }

        // Hàm hỗ trợ kiểm tra tồn tại
        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.Id == id);
        }
    }
}