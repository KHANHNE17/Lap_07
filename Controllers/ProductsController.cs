using Lap_07.Data;
using Lap_07.Models;
using Microsoft.AspNetCore.Authorization; // ĐÃ THÊM: Thư viện quản lý phân quyền
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Lap_07.Controllers
{
    
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ProductsController(ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: Products (Cả Admin và Staff đều xem được danh sách và có phân trang)
        public async Task<IActionResult> Index(int? page)
        {
            int pageSize = 5; // Đã thêm: hiển thị 5 sản phẩm trên mỗi trang
            int pageNumber = page ?? 1;

            var productsQuery = _context.Products.Include(p => p.Category);

            int totalItems = await productsQuery.CountAsync();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            var products = await productsQuery
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = totalPages;

            return View(products);
        }

        // GET: Products/Details/5 (Cả Admin và Staff đều xem được)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.ProductId == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // GET: Products/Create
        [Authorize(Roles = "Admin")] // ĐÃ THÊM: Chỉ có Admin mới được vào trang tạo mới
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(
                _context.Categories,
                "CategoryId",
                "Name");

            return View();
        }

        // POST: Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")] // ĐÃ THÊM: Chỉ có Admin mới được tạo sản phẩm
        public async Task<IActionResult> Create(
            Product product,
            IFormFile imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null)
                {
                    string folder = Path.Combine(
                        _environment.WebRootPath,
                        "images");

                    if (!Directory.Exists(folder))
                    {
                        Directory.CreateDirectory(folder);
                    }

                    string fileName = Guid.NewGuid().ToString()
                                      + "_"
                                      + imageFile.FileName;

                    string filePath = Path.Combine(folder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    product.ImageUrl = "/images/" + fileName;
                }

                _context.Add(product);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["CategoryId"] = new SelectList(
                _context.Categories,
                "CategoryId",
                "Name",
                product.CategoryId);

            return View(product);
        }

        // GET: Products/Edit/5
        [Authorize(Roles = "Admin")] // ĐÃ THÊM: Chỉ có Admin mới được vào trang sửa
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            ViewData["CategoryId"] = new SelectList(
                _context.Categories,
                "CategoryId",
                "Name",
                product.CategoryId);

            return View(product);
        }

        // POST: Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")] // ĐÃ THÊM: Chỉ có Admin mới được lưu chỉnh sửa
        public async Task<IActionResult> Edit(
            int id,
            Product product,
            IFormFile imageFile)
        {
            if (id != product.ProductId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var oldProduct = await _context.Products
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.ProductId == id);

                if (imageFile != null)
                {
                    string folder = Path.Combine(
                        _environment.WebRootPath,
                        "images");

                    string fileName = Guid.NewGuid().ToString()
                                      + "_"
                                      + imageFile.FileName;

                    string filePath = Path.Combine(folder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    product.ImageUrl = "/images/" + fileName;
                }
                else
                {
                    product.ImageUrl = oldProduct?.ImageUrl;
                }

                _context.Update(product);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["CategoryId"] = new SelectList(
                _context.Categories,
                "CategoryId",
                "Name",
                product.CategoryId);

            return View(product);
        }

        // GET: Products/Delete/5
        [Authorize(Roles = "Admin")] // ĐÃ THÊM: Chỉ có Admin mới được xem trang xóa
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.ProductId == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")] // ĐÃ THÊM: Chỉ có Admin mới được thực hiện hành động xóa
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product != null)
            {
                _context.Products.Remove(product);

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}