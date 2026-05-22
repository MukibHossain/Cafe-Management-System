using DailyCup.Data;
using DailyCup.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace DailyCup.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController(ApplicationDbContext context, IWebHostEnvironment env) : Controller
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IWebHostEnvironment _env = env;

        // ── Main Dashboard ─────────────────────────────────────────────────
        public async Task<IActionResult> Index()
        {
            var totalOrders    = await _context.Orders.CountAsync();
            var totalRevenue   = await _context.Orders.Where(o => o.Status != OrderStatus.Cancelled).SumAsync(o => (decimal?)o.TotalAmount) ?? 0;
            var totalUsers     = await _context.Users.CountAsync(u => u.Role == UserRole.Customer);
            var lowStockItems  = await _context.Inventories.CountAsync(i => i.CurrentStock <= i.LowStockThreshold);
            var totalReviews   = await _context.Reviews.CountAsync();

            ViewBag.TotalOrders  = totalOrders;
            ViewBag.TotalRevenue = totalRevenue;
            ViewBag.TotalUsers   = totalUsers;
            ViewBag.LowStockItems = lowStockItems;
            ViewBag.TotalReviews = totalReviews;

            var recentOrders = await _context.Orders
                .Include(o => o.User)
                .OrderByDescending(o => o.OrderDate)
                .Take(5)
                .ToListAsync();

            return View(recentOrders);
        }

        // ── Analytics Dashboard ────────────────────────────────────────────
        public async Task<IActionResult> Analytics()
        {
            // Daily revenue last 7 days
            var sevenDaysAgo = DateTime.UtcNow.AddDays(-7).Date;
            var dailyRevenue = await _context.Orders
                .Where(o => o.OrderDate >= sevenDaysAgo && o.Status != OrderStatus.Cancelled)
                .GroupBy(o => o.OrderDate.Date)
                .Select(g => new { Date = g.Key, Revenue = g.Sum(o => o.TotalAmount), Count = g.Count() })
                .OrderBy(g => g.Date)
                .ToListAsync();

            // Top-selling products
            var topProducts = await _context.OrderDetails
                .Include(od => od.Product)
                .GroupBy(od => new { od.ProductId, od.Product!.Name })
                .Select(g => new { g.Key.Name, Qty = g.Sum(od => od.Quantity), Revenue = g.Sum(od => od.Quantity * od.UnitPrice) })
                .OrderByDescending(g => g.Qty)
                .Take(5)
                .ToListAsync();

            // Orders by status
            var ordersByStatus = await _context.Orders
                .GroupBy(o => o.Status)
                .Select(g => new { Status = g.Key.ToString(), Count = g.Count() })
                .ToListAsync();

            // Peak ordering hours (count per hour)
            var peakHours = await _context.Orders
                .GroupBy(o => o.OrderDate.Hour)
                .Select(g => new { Hour = g.Key, Count = g.Count() })
                .OrderBy(g => g.Hour)
                .ToListAsync();

            // Category sales
            var categorySales = await _context.OrderDetails
                .Include(od => od.Product)
                .GroupBy(od => od.Product!.Category)
                .Select(g => new { Category = g.Key, Qty = g.Sum(od => od.Quantity) })
                .OrderByDescending(g => g.Qty)
                .ToListAsync();

            ViewBag.DailyRevenue    = dailyRevenue.Select(d => new { date = d.Date.ToString("MMM dd"), revenue = d.Revenue, count = d.Count }).ToList();
            ViewBag.TopProducts     = topProducts.Select(p => new { name = p.Name, qty = p.Qty, revenue = p.Revenue }).ToList();
            ViewBag.OrdersByStatus  = ordersByStatus.Select(s => new { status = s.Status, count = s.Count }).ToList();
            ViewBag.PeakHours       = peakHours.Select(h => new { hour = h.Hour, count = h.Count }).ToList();
            ViewBag.CategorySales   = categorySales.Select(c => new { category = c.Category, qty = c.Qty }).ToList();
            ViewBag.TotalRevenue    = dailyRevenue.Sum(d => d.Revenue);
            ViewBag.TotalOrders     = await _context.Orders.CountAsync();

            return View();
        }

        // ── Menu CRUD ──────────────────────────────────────────────────────
        public async Task<IActionResult> Menu()
        {
            var products = await _context.Products.OrderBy(p => p.Category).ThenBy(p => p.Name).ToListAsync();
            return View(products);
        }

        public IActionResult CreateProduct() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProduct(Product product, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_env.WebRootPath, "images");
                    if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + imageFile.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(fileStream);
                    }
                    product.ImageUrl = "/images/" + uniqueFileName;
                }
                else if (string.IsNullOrEmpty(product.ImageUrl))
                {
                    product.ImageUrl = "/assets/hero-cafe-DmR8MqQT.jpg";
                }
                _context.Add(product);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"✓ '{product.Name}' added to the menu!";
                return RedirectToAction(nameof(Menu));
            }
            return View(product);
        }

        public async Task<IActionResult> EditProduct(int? id)
        {
            if (id == null) return NotFound();
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProduct(int id, Product product, IFormFile? imageFile)
        {
            if (id != product.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try 
                { 
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        string uploadsFolder = Path.Combine(_env.WebRootPath, "images");
                        if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);
                        string uniqueFileName = Guid.NewGuid().ToString() + "_" + imageFile.FileName;
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await imageFile.CopyToAsync(fileStream);
                        }
                        product.ImageUrl = "/images/" + uniqueFileName;
                    }
                    _context.Update(product); 
                    await _context.SaveChangesAsync(); 
                }
                catch (DbUpdateConcurrencyException) { if (!ProductExists(product.Id)) return NotFound(); else throw; }
                TempData["SuccessMessage"] = $"✓ '{product.Name}' updated successfully!";
                return RedirectToAction(nameof(Menu));
            }
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"✓ Product deleted.";
            }
            return RedirectToAction(nameof(Menu));
        }

        private bool ProductExists(int id) => _context.Products.Any(e => e.Id == id);

        // ── Inventory ──────────────────────────────────────────────────────
        public async Task<IActionResult> Inventory()
        {
            var inventory = await _context.Inventories.OrderBy(i => i.Name).ToListAsync();
            return View(inventory);
        }

        public IActionResult CreateInventory() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateInventory(Inventory item)
        {
            if (ModelState.IsValid)
            {
                _context.Inventories.Add(item);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"✓ '{item.Name}' added to inventory!";
                return RedirectToAction(nameof(Inventory));
            }
            return View(item);
        }

        public async Task<IActionResult> EditInventory(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Inventories.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditInventory(int id, Inventory item)
        {
            if (id != item.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try { _context.Update(item); await _context.SaveChangesAsync(); }
                catch (DbUpdateConcurrencyException) { if (!_context.Inventories.Any(e => e.Id == item.Id)) return NotFound(); else throw; }
                TempData["SuccessMessage"] = $"✓ '{item.Name}' updated successfully!";
                return RedirectToAction(nameof(Inventory));
            }
            return View(item);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStock(int id, decimal addedStock)
        {
            var item = await _context.Inventories.FindAsync(id);
            if (item != null)
            {
                item.CurrentStock += addedStock;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"✓ Added {addedStock} {item.Unit} to {item.Name}.";
            }
            return RedirectToAction(nameof(Inventory));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteInventory(int id)
        {
            var item = await _context.Inventories.FindAsync(id);
            if (item != null)
            {
                _context.Inventories.Remove(item);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"✓ '{item.Name}' removed from inventory.";
            }
            return RedirectToAction(nameof(Inventory));
        }

        // ── Staff Management ───────────────────────────────────────────────
        public async Task<IActionResult> Staff()
        {
            var staff = await _context.Users
                .Where(u => u.Role != UserRole.Customer)
                .OrderBy(u => u.Role)
                .ThenBy(u => u.Username)
                .ToListAsync();
            return View(staff);
        }

        public IActionResult CreateStaff() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateStaff(string username, string password, UserRole role)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "Username and password are required.");
                return View();
            }

            if (await _context.Users.AnyAsync(u => u.Username == username))
            {
                ModelState.AddModelError("", $"Username '{username}' is already taken.");
                return View();
            }

            var user = new User
            {
                Username = username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Role = role,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"✓ {role} account '{username}' created successfully!";
            return RedirectToAction(nameof(Staff));
        }

        [HttpPost]
        public async Task<IActionResult> ChangeStaffRole(int id, UserRole newRole)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null && user.Role != UserRole.Admin)
            {
                user.Role = newRole;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"✓ {user.Username}'s role changed to {newRole}.";
            }
            return RedirectToAction(nameof(Staff));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteStaff(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null && user.Role != UserRole.Admin)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"✓ Staff account '{user.Username}' removed.";
            }
            return RedirectToAction(nameof(Staff));
        }
    }
}
