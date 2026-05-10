using Microsoft.AspNetCore.Mvc;
using FlowerShop.DbContext;
using FlowerShop.Models;
using FlowerShop.View_Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization; 
using Microsoft.AspNetCore.Identity;

namespace FlowerShop.Controllers
{
    [Authorize(Roles = "Admin")] 
    public class AdminController : Controller
    {
        private readonly FlowerDBContext _db;
        private readonly IWebHostEnvironment _env;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(FlowerDBContext db, IWebHostEnvironment env, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _env = env;
            _userManager = userManager;
        }

        public async Task<IActionResult> Messages() => View(await _db.Messages.ToListAsync());

        public async Task<IActionResult> DeleteMessage(int id)
        {
            var msg = await _db.Messages.FindAsync(id);
            if (msg != null) { _db.Messages.Remove(msg); await _db.SaveChangesAsync(); }
            return RedirectToAction("Messages");
        }

        public async Task<IActionResult> Users() => View(await _userManager.Users.ToListAsync());

        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null) await _userManager.DeleteAsync(user);
            return RedirectToAction("Users");
        }

        [HttpGet]
        public async Task<IActionResult> EditProduct(int id) => View(await _db.Products.FindAsync(id));

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalPendings = await _db.Orders
                .Where(o => o.PaymentStatus == "pending")
                .SumAsync(o => o.TotalPrice);

            ViewBag.TotalCompleted = await _db.Orders
                .Where(o => o.PaymentStatus == "completed")
                .SumAsync(o => o.TotalPrice);

            ViewBag.OrdersCount = await _db.Orders.CountAsync();
            ViewBag.ProductsCount = await _db.Products.CountAsync();

            var allUsers = await _userManager.Users.ToListAsync();
            ViewBag.UsersCount = allUsers.Count;
            ViewBag.MessagesCount = await _db.Messages.CountAsync();

            return View();
        }

        public async Task<IActionResult> Products()
        {
            var products = await _db.Products.ToListAsync();
            return View(products);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddProduct(AddProductViewModel model)
        {
            if (!ModelState.IsValid) return RedirectToAction("Products");

            string imageName = "default.png";
            if (model.Image != null)
            {
                imageName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(model.Image.FileName);
                string uploadPath = Path.Combine(_env.WebRootPath, "uploads", imageName);
                using var stream = new FileStream(uploadPath, FileMode.Create);
                await model.Image.CopyToAsync(stream);
            }

            _db.Products.Add(new Product
            {
                Name = model.Name,
                Price = model.Price,
                Description = model.Details,
                ImagePath = imageName
            });
            await _db.SaveChangesAsync();

            TempData["Success"] = "Product added successfully!";
            return RedirectToAction("Products");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProduct(int id, string name, decimal price, string details, IFormFile? image)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();

            product.Name = name;
            product.Price = price;
            product.Description = details;

            if (image != null && image.Length > 0)
            {
                string fileName = Path.GetFileName(image.FileName);

                string uploadPath = Path.Combine(_env.WebRootPath, "uploads", fileName);

                using (var stream = new FileStream(uploadPath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }

                product.ImagePath = fileName;
            }

            await _db.SaveChangesAsync();
            TempData["Success"] = "product updated successfully!";
            return RedirectToAction("Products");
        }

        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _db.Products.FindAsync(id);

            if (product != null)
            {
                if (!string.IsNullOrEmpty(product.ImagePath))
                {
                    string imgPath = Path.Combine(_env.WebRootPath, "uploads", product.ImagePath);

                    if (System.IO.File.Exists(imgPath))
                    {
                        System.IO.File.Delete(imgPath);
                    }
                }

                var relatedCarts = _db.Carts.Where(c => c.ProductId == id);
                _db.Carts.RemoveRange(relatedCarts);

                var relatedWishlist = _db.Wishlists.Where(w => w.ProductId == id);
                _db.Wishlists.RemoveRange(relatedWishlist);

                _db.Products.Remove(product);

                await _db.SaveChangesAsync();

                TempData["Success"] = "Product and its image deleted successfully!";
            }
            else
            {
                TempData["Error"] = "Product not found!";
            }

            return RedirectToAction("Products");
        }

    }
}