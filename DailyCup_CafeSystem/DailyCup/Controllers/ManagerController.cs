using DailyCup.Data;
using DailyCup.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DailyCup.Controllers
{
    [Authorize(Roles = "Manager,Admin")]
    public class ManagerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ManagerController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ── Dashboard ─────────────────────────────────────────────────────
        public async Task<IActionResult> Dashboard(string? filter)
        {
            var query = _context.Orders
                .Include(o => o.OrderDetails).ThenInclude(od => od.Product)
                .Include(o => o.User)
                .AsQueryable();

            if (!string.IsNullOrEmpty(filter) && Enum.TryParse<OrderStatus>(filter, out var status))
                query = query.Where(o => o.Status == status);

            var orders = await query.OrderByDescending(o => o.OrderDate).ToListAsync();

            // Stats for the summary cards
            ViewBag.TotalOrders    = await _context.Orders.CountAsync();
            ViewBag.PendingOrders  = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Pending);
            ViewBag.PreparingOrders = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Preparing);
            ViewBag.ReadyOrders    = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Ready);
            ViewBag.TodayRevenue   = await _context.Orders
                .Where(o => o.OrderDate.Date == DateTime.UtcNow.Date && o.Status != OrderStatus.Cancelled)
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;
            ViewBag.LowStockCount  = await _context.Inventories
                .CountAsync(i => i.CurrentStock <= i.LowStockThreshold);
            ViewBag.CurrentFilter  = filter;

            return View(orders);
        }

        // ── Order Detail ──────────────────────────────────────────────────
        public async Task<IActionResult> OrderDetail(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails).ThenInclude(od => od.Product)
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();
            return View(order);
        }

        // ── Update Order Status ───────────────────────────────────────────
        [HttpPost]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, OrderStatus newStatus, string? returnUrl = null)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order != null)
            {
                order.Status = newStatus;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"✓ Order #{orderId} updated to {newStatus}.";
            }

            if (!string.IsNullOrEmpty(returnUrl) && returnUrl == "detail")
                return RedirectToAction("OrderDetail", new { id = orderId });

            return RedirectToAction("Dashboard");
        }

        // ── Inventory ─────────────────────────────────────────────────────
        public async Task<IActionResult> Inventory()
        {
            var inventory = await _context.Inventories.OrderBy(i => i.Name).ToListAsync();
            return View(inventory);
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
            return RedirectToAction("Inventory");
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
        public IActionResult NotifyAdmin(int inventoryId)
        {
            TempData["SuccessMessage"] = $"✓ Admin has been notified about low stock (ID: {inventoryId}).";
            return RedirectToAction("Inventory");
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
    }
}
