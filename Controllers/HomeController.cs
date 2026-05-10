using Microsoft.AspNetCore.Mvc;
using FlowerShop.DbContext;
using FlowerShop.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

namespace FlowerShop.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly FlowerDBContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(FlowerDBContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        private int GetUserId() => int.Parse(_userManager.GetUserId(User));

        public async Task<IActionResult> Index()
        {
            var products = await _db.Products.Take(6).ToListAsync();
            if (User.Identity.IsAuthenticated)
            {
                int userId = int.Parse(_userManager.GetUserId(User));

                ViewBag.CartCount = await _db.Carts
                    .Where(c => c.UserId == userId).CountAsync();

                ViewBag.WishlistCount = await _db.Wishlists
                    .Where(w => w.UserId == userId).CountAsync();
            }
            return View(products);
        }

        public IActionResult About() => View();
        public IActionResult Contact() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(string name, string email, string number, string message)
        {
            int userId = GetUserId();
            var exists = await _db.Messages.AnyAsync(m => m.UserId == userId && m.MessageText == message);

            if (exists)
            {
                TempData["Error"] = "message sent already!";
            }
            else
            {
                _db.Messages.Add(new Message
                {
                    UserId = userId,
                    Name = name,
                    Email = email,
                    Number = number,
                    MessageText = message
                });
                await _db.SaveChangesAsync();
                TempData["Success"] = "message sent successfully!";
            }
            return RedirectToAction("Contact");
        }

        public async Task<IActionResult> AddToWishlist(int productId)
        {
            int userId = GetUserId();
            bool inWishlist = await _db.Wishlists.AnyAsync(w => w.ProductId == productId && w.UserId == userId);

            if (inWishlist)
            {
                TempData["Error"] = "already added to wishlist";
            }
            else
            {
                _db.Wishlists.Add(new Wishlist { UserId = userId, ProductId = productId });
                await _db.SaveChangesAsync();
                TempData["Success"] = "product added to wishlist";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int productQuantity)
        {
            int userId = GetUserId();

            bool inCart = await _db.Carts.AnyAsync(c => c.ProductId == productId && c.UserId == userId);

            if (inCart)
            {
                TempData["Error"] = "already added to cart";
            }
            else
            {
                var wishItem = await _db.Wishlists.FirstOrDefaultAsync(w => w.ProductId == productId && w.UserId == userId);
                if (wishItem != null) _db.Wishlists.Remove(wishItem);

                _db.Carts.Add(new Cart
                {
                    UserId = userId,
                    ProductId = productId,
                    Quantity = productQuantity
                });

                await _db.SaveChangesAsync();
                TempData["Success"] = "product added to cart";
            }

            return RedirectToAction("Index");
        }
    }
}