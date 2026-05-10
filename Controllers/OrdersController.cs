using FlowerShop.DbContext;
using FlowerShop.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

[Authorize]
public class OrdersController : Controller
{
    private readonly FlowerDBContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public OrdersController(FlowerDBContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    private int GetUserId() => int.Parse(_userManager.GetUserId(User));

    public async Task<IActionResult> Index()
    {
        int userId = GetUserId();

        var orders = await _db.Orders
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.PlacedOn)
            .ToListAsync();

        ViewBag.UserId = userId;
        ViewBag.OrdersCount = orders.Count;

        return View(orders);
    }
}