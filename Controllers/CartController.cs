using FlowerShop.DbContext;
using FlowerShop.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace FlowerShop.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly FlowerDBContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public CartController(FlowerDBContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        private int GetUserId() => int.Parse(_userManager.GetUserId(User));

        public async Task<IActionResult> Index()
        {
            int userId = GetUserId();

            var cartItems = await _db.Carts
                .Include(c => c.Product)
                .Where(c => c.UserId == userId)
                .ToListAsync();

            decimal grandTotal = cartItems.Sum(c => c.Product.Price * c.Quantity);

            ViewBag.GrandTotal = grandTotal;
            ViewBag.CartCount = cartItems.Count;
            return View(cartItems);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int cartId, int cartQuantity)
        {
            var item = await _db.Carts.FindAsync(cartId);
            if (item != null)
            {
                item.Quantity = cartQuantity;
                await _db.SaveChangesAsync();
                TempData["Success"] = "Cart quantity updated!";
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.Carts.FindAsync(id);
            if (item != null)
            {
                _db.Carts.Remove(item);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Item removed!";
            }
            return RedirectToAction("Index");
        }

        // ملاحظة: بدون [HttpPost] ليعمل مع رابط الـ <a>
        public async Task<IActionResult> DeleteAll()
        {
            int userId = GetUserId();   // ← صحيح (int)

            var items = await _db.Carts
                .Where(c => c.UserId == userId)
                .ToListAsync();

            if (items.Any())
            {
                _db.Carts.RemoveRange(items);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Cart cleared successfully!";
            }

            return RedirectToAction("Index");
        }
    }
}