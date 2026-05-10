using Microsoft.AspNetCore.Mvc;
using FlowerShop.DbContext;
using FlowerShop.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

namespace FlowerShop.Controllers
{
    [Authorize]
    public class WishlistController : Controller
    {
        private readonly FlowerDBContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public WishlistController(FlowerDBContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        private int GetUserId() => int.Parse(_userManager.GetUserId(User));

        public async Task<IActionResult> Index()
        {
            int userId = GetUserId();

            var items = await _db.Wishlists
                .Include(w => w.Product)
                .Where(w => w.UserId == userId)
                .ToListAsync();

            ViewBag.WishlistCount = items.Count;
            return View(items);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int productId)
        {
            int userId = GetUserId();

            var item = await _db.Carts
                .FirstOrDefaultAsync(c => c.ProductId == productId && c.UserId == userId);

            if (item == null)
            {
                _db.Carts.Add(new Cart
                {
                    UserId = userId,
                    ProductId = productId,
                    Quantity = 1
                });

                await _db.SaveChangesAsync();
            }

            TempData["Success"] = "Added to cart";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.Wishlists.FindAsync(id);

            if (item != null && item.UserId == GetUserId())
            {
                _db.Wishlists.Remove(item);
                await _db.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> DeleteAll()
        {
            int userId = GetUserId();

            var items = _db.Wishlists.Where(w => w.UserId == userId);
            _db.Wishlists.RemoveRange(items);

            await _db.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}