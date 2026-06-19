using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PizzaShopApp.Data;
using PizzaShopApp.Models;

namespace PizzaShopApp.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    
    public async Task<IActionResult> Index()
    {
        var firstProducts = await _context.Products
            .OrderBy(p => p.Id)
            .Take(6)
            .ToListAsync();
        
        
        ViewBag.Banner = await _context.AdBlocks.FirstOrDefaultAsync(a => a.PageName == "Главная");

        return View(firstProducts);
    }

    
    [HttpGet]
    public async Task<IActionResult> GetProductsAPI(int skip, int take = 6)
    {
        var products = await _context.Products
            .OrderBy(p => p.Id)
            .Skip(skip)
            .Take(take)
            .ToListAsync();

        return Json(products);
    }

    
    public async Task<IActionResult> Details(int id)
    {
        var product = await _context.Products
            .Include(p => p.Reviews)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
        {
            return NotFound(); // Сработает наша переадресация 404 на главную
        }

        return View(product);
    }

    
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> AddReview(int productId, string text)
    {
        if (!string.IsNullOrWhiteSpace(text))
        {
            var review = new Review
            {
                ProductId = productId,
                Text = text,
                UserEmail = User.Identity?.Name ?? "Гость",
                CreatedAt = DateTime.UtcNow
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction("Details", new { id = productId });
    }

    
    [HttpPost]
    public async Task<IActionResult> SendContactMessage(ContactMessage model)
    {
        if (ModelState.IsValid)
        {
            _context.ContactMessages.Add(model);
            await _context.SaveChangesAsync();

            
            Console.WriteLine($"!!! УВЕДОМЛЕНИЕ: Письмо успешно отправлено на Email: {AdminController.NotificationEmail} !!!");

            TempData["SuccessMessage"] = "Ваше сообщение успешно отправлено администратору!";
        }
        return RedirectToAction("Index");
    }

    public IActionResult Privacy()
    {
        return View();
    }
}
