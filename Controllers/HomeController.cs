using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RitmoSport.Data;

namespace RitmoSport.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? category, string? search)
    {
        var query = _context.Products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(category) && category != "Todos")
        {
            query = query.Where(p => p.Category == category);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(p =>
                p.Name.ToLower().Contains(term) ||
                p.Description.ToLower().Contains(term) ||
                p.Category.ToLower().Contains(term));
        }

        var products = await query.OrderByDescending(p => p.Id).ToListAsync();
        ViewBag.SelectedCategory = string.IsNullOrWhiteSpace(category) ? "Todos" : category;
        ViewBag.SearchTerm = search;

        return View(products);
    }

    public IActionResult Error()
    {
        return View();
    }
}
