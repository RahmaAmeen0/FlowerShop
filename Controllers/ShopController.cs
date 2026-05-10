using Microsoft.AspNetCore.Mvc;
using FlowerShop.DbContext;
using FlowerShop.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

namespace FlowerShop.Controllers
{
    [Authorize]
    public class ShopController : Controller
    {
        private readonly FlowerDBContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public ShopController(FlowerDBContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        private int GetUserId() => int.Parse(_userManager.GetUserId(User));

        public async Task<IActionResult> Index()
        {
            var products = await _db.Products.ToListAsync();
            return View(products);
        }

        public async Task<IActionResult> View(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpGet]
        public async Task<IActionResult> Search(string? q)
        {
            var results = await _db.Products
                .Where(p => string.IsNullOrEmpty(q) ||
                            p.Name.Contains(q) ||
                            p.Description.Contains(q))
                .ToListAsync();

            ViewBag.Query = q;
            return View(results);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToWishlist(int productId, string returnUrl)
        {
            int userId = GetUserId();

            bool exists = await _db.Wishlists
                .AnyAsync(w => w.ProductId == productId && w.UserId == userId);

            if (!exists)
            {
                _db.Wishlists.Add(new Wishlist
                {
                    UserId = userId,
                    ProductId = productId
                });

                await _db.SaveChangesAsync();
                TempData["Success"] = "Added to wishlist";
            }

            return LocalRedirect(returnUrl ?? "/Shop");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int productId, int productQuantity)
        {
            int userId = GetUserId();

            var item = await _db.Carts
                .FirstOrDefaultAsync(c => c.ProductId == productId && c.UserId == userId);

            if (item != null)
            {
                item.Quantity += productQuantity;
            }
            else
            {
                _db.Carts.Add(new Cart
                {
                    UserId = userId,
                    ProductId = productId,
                    Quantity = productQuantity
                });
            }

            await _db.SaveChangesAsync();
            TempData["Success"] = "Added to cart";

            return RedirectToAction("Index");
        }
    }
}