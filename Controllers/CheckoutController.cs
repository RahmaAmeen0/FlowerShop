using Microsoft.AspNetCore.Mvc;
using FlowerShop.DbContext;
using FlowerShop.Models;
using FlowerShop.View_Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

namespace FlowerShop.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly FlowerDBContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public CheckoutController(FlowerDBContext db, UserManager<ApplicationUser> userManager)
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

            if (!cartItems.Any())
            {
                TempData["Error"] = "Your cart is empty!";
                return RedirectToAction("Index", "Cart");
            }

            ViewBag.UserId = userId;
            ViewBag.CartCount = cartItems.Count;

            return View(cartItems);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
        {
            try
            {
                int userId = GetUserId();

                var cartItems = await _db.Carts
                    .Include(c => c.Product)
                    .Where(c => c.UserId == userId)
                    .ToListAsync();

                if (!cartItems.Any())
                {
                    TempData["Error"] = "Your cart is empty!";
                    return RedirectToAction("Index", "Cart");
                }

                decimal total = cartItems.Sum(c => c.Product.Price * c.Quantity);
                var productsList = cartItems.Select(c => $"{c.Product.Name} ({c.Quantity})");
                string totalProducts = string.Join(", ", productsList);

                string address = $"flat no. {model.Flat}, {model.Street}, {model.City}, {model.Country} - {model.PinCode}";

                var order = new Order
                {
                    UserId = userId,
                    Name = model.Name,
                    Number = model.Number,
                    Email = model.Email,
                    Method = model.Method,
                    Address = address,
                    TotalProducts = totalProducts,
                    TotalPrice = total,
                    PlacedOn = DateTime.Now.ToString("dd-MMM-yyyy"),
                    PaymentStatus = "pending"
                };

                _db.Orders.Add(order);
                _db.Carts.RemoveRange(cartItems);
                await _db.SaveChangesAsync();

                TempData["Success"] = "Order placed successfully!";
                return RedirectToAction("Index", "Orders");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error: " + ex.Message;
                return RedirectToAction("Index", "Cart");
            }
        }
    }
}