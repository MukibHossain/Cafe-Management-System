using DailyCup.Data;
using DailyCup.Extensions;
using DailyCup.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DailyCup.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ApplicationDbContext _context;
        public CustomerController(ApplicationDbContext context) { _context = context; }

        // ── Public Menu ───────────────────────────────────────────────────
        public async Task<IActionResult> Index(string? category)
        {
            var query = _context.Products.Where(p => p.IsAvailable);
            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(p => p.Category == category);

            var products = await query.OrderBy(p => p.Category).ThenBy(p => p.Name).ToListAsync();
            var categories = await _context.Products.Where(p => p.IsAvailable)
                                .Select(p => p.Category).Distinct().OrderBy(c => c).ToListAsync();

            // Load ratings per product
            var ratings = await _context.Reviews
                .GroupBy(r => r.ProductId)
                .Select(g => new { ProductId = g.Key, Avg = g.Average(r => (double)r.Rating), Count = g.Count() })
                .ToDictionaryAsync(g => g.ProductId, g => new { g.Avg, g.Count });

            ViewBag.Categories = categories;
            ViewBag.SelectedCategory = category;
            ViewBag.Ratings = ratings;
            return View(products);
        }

        // ── Cart ──────────────────────────────────────────────────────────
        [Authorize(Roles = "Customer")]
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null || !product.IsAvailable) return NotFound();

            var cart = HttpContext.Session.Get<List<CartItem>>("Cart") ?? new List<CartItem>();
            var existing = cart.FirstOrDefault(c => c.ProductId == productId);
            if (existing != null) existing.Quantity += quantity;
            else cart.Add(new CartItem { ProductId = product.Id, ProductName = product.Name, UnitPrice = product.Price, Quantity = quantity, ImageUrl = product.ImageUrl });

            HttpContext.Session.Set("Cart", cart);
            TempData["SuccessMessage"] = $"✓ {product.Name} added to cart!";
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Customer")]
        public IActionResult Cart()
        {
            var cart = HttpContext.Session.Get<List<CartItem>>("Cart") ?? new List<CartItem>();
            return View(cart);
        }

        [Authorize(Roles = "Customer")]
        [HttpPost]
        public IActionResult UpdateCart(int productId, int quantity)
        {
            var cart = HttpContext.Session.Get<List<CartItem>>("Cart") ?? new List<CartItem>();
            var item = cart.FirstOrDefault(c => c.ProductId == productId);
            if (item != null)
            {
                if (quantity <= 0) cart.Remove(item);
                else item.Quantity = quantity;
                HttpContext.Session.Set("Cart", cart);
            }
            return RedirectToAction("Cart");
        }

        [Authorize(Roles = "Customer")]
        [HttpPost]
        public IActionResult RemoveFromCart(int productId)
        {
            var cart = HttpContext.Session.Get<List<CartItem>>("Cart") ?? new List<CartItem>();
            var item = cart.FirstOrDefault(c => c.ProductId == productId);
            if (item != null) { cart.Remove(item); HttpContext.Session.Set("Cart", cart); }
            return RedirectToAction("Cart");
        }

        // ── Checkout & Orders ─────────────────────────────────────────────
        [Authorize(Roles = "Customer")]
        [HttpGet]
        public IActionResult Checkout()
        {
            var cart = HttpContext.Session.Get<List<CartItem>>("Cart") ?? new List<CartItem>();
            if (!cart.Any()) return RedirectToAction("Cart");
            return View(cart);
        }

        [Authorize(Roles = "Customer")]
        [HttpPost]
        public async Task<IActionResult> PlaceOrder()
        {
            var cart = HttpContext.Session.Get<List<CartItem>>("Cart") ?? new List<CartItem>();
            if (!cart.Any()) return RedirectToAction("Cart");

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                Status = OrderStatus.Pending,
                PaymentStatus = true,
                TotalAmount = cart.Sum(c => c.Total)
            };
            foreach (var item in cart)
                order.OrderDetails.Add(new OrderDetail { ProductId = item.ProductId, Quantity = item.Quantity, UnitPrice = item.UnitPrice });

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            HttpContext.Session.Remove("Cart");
            return RedirectToAction("OrderConfirmation", new { id = order.Id });
        }

        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> OrderConfirmation(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var order = await _context.Orders
                .Include(o => o.OrderDetails).ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);
            if (order == null) return NotFound();
            return View(order);
        }

        // ── My Orders with Live Tracking ──────────────────────────────────
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> MyOrders()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var orders = await _context.Orders
                .Include(o => o.OrderDetails).ThenInclude(od => od.Product)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            // Get product IDs the customer has purchased and completed
            var reviewedProductIds = await _context.Reviews
                .Where(r => r.UserId == userId)
                .Select(r => r.ProductId)
                .ToListAsync();

            ViewBag.ReviewedProductIds = reviewedProductIds;
            return View(orders);
        }

        // ── Order Tracking Detail ─────────────────────────────────────────
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> TrackOrder(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var order = await _context.Orders
                .Include(o => o.OrderDetails).ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);
            if (order == null) return NotFound();
            return View(order);
        }

        // ── User Profile ──────────────────────────────────────────────────
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Profile()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound();

            var orders = await _context.Orders
                .Include(o => o.OrderDetails).ThenInclude(od => od.Product)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            var favorites = orders
                .SelectMany(o => o.OrderDetails)
                .Where(d => d.Product != null)
                .GroupBy(d => d.Product!.Name)
                .OrderByDescending(g => g.Sum(d => d.Quantity))
                .Take(3)
                .Select(g => new FavoriteItem { Name = g.Key, Times = g.Sum(d => d.Quantity) })
                .ToList();

            List<Product> allProducts;
            try { allProducts = await _context.Products.Where(p => p.IsAvailable).OrderBy(p => p.Name).ToListAsync(); }
            catch { allProducts = new List<Product>(); }

            ViewBag.User = user;
            ViewBag.TotalOrders = orders.Count;
            ViewBag.TotalSpent = orders.Where(o => o.Status != OrderStatus.Cancelled).Sum(o => o.TotalAmount);
            ViewBag.Favorites = favorites;
            ViewBag.AllProducts = allProducts;
            return View(orders);
        }

        [Authorize(Roles = "Customer")]
        [HttpPost]
        public async Task<IActionResult> SetFavoriteOrder(int? favoriteProductId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                user.FavoriteProductId = favoriteProductId;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "✓ Favorite order updated!";
            }
            return RedirectToAction("Profile");
        }

        // ── Reviews & Ratings ─────────────────────────────────────────────
        [Authorize(Roles = "Customer")]
        [HttpPost]
        public async Task<IActionResult> SubmitReview(int orderId, int productId, int rating, string comment)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // ensure the customer actually ordered this product
            var ordered = await _context.OrderDetails
                .AnyAsync(od => od.OrderId == orderId && od.ProductId == productId && _context.Orders.Any(o => o.Id == orderId && o.UserId == userId));

            if (!ordered) return Forbid();

            // prevent duplicate reviews
            var existing = await _context.Reviews.FirstOrDefaultAsync(r => r.UserId == userId && r.ProductId == productId && r.OrderId == orderId);
            if (existing != null)
            {
                existing.Rating = rating;
                existing.Comment = comment;
                existing.CreatedAt = DateTime.UtcNow;
            }
            else
            {
                _context.Reviews.Add(new Review { UserId = userId, ProductId = productId, OrderId = orderId, Rating = rating, Comment = comment });
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "✓ Thanks for your review!";
            return RedirectToAction("MyOrders");
        }
    }
}
