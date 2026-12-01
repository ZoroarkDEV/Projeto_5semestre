using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RitmoSport.Data;
using RitmoSport.Models;

namespace RitmoSport.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly AppDbContext _context;

    public AdminController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? editId)
    {
        var products = await _context.Products.OrderByDescending(p => p.Id).ToListAsync();
        var orders = await _context.Orders
            .Include(o => o.Items)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        var formProduct = editId.HasValue
            ? await _context.Products.FindAsync(editId.Value) ?? new Product()
            : new Product();

        var vm = new AdminDashboardViewModel
        {
            Products = products,
            Orders = orders,
            FormProduct = formProduct,
            TotalProducts = products.Count,
            ActiveCategories = products.Select(p => p.Category).Distinct().Count(),
            AveragePrice = products.Any() ? products.Average(p => p.Price) : 0m,
            TotalOrders = orders.Count
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveProduct([Bind(Prefix = "FormProduct")] Product product)
    {
        if (!ModelState.IsValid)
        {
            var products = await _context.Products.OrderByDescending(p => p.Id).ToListAsync();
            var orders = await _context.Orders.Include(o => o.Items).OrderByDescending(o => o.CreatedAt).ToListAsync();
            return View("Index", new AdminDashboardViewModel
            {
                Products = products,
                Orders = orders,
                FormProduct = product,
                TotalProducts = products.Count,
                ActiveCategories = products.Select(p => p.Category).Distinct().Count(),
                AveragePrice = products.Any() ? products.Average(p => p.Price) : 0m,
                TotalOrders = orders.Count
            });
        }

        if (string.IsNullOrWhiteSpace(product.ImageUrl))
        {
            product.ImageUrl = "/assets/product-shirt.jpg";
        }

        if (product.Id == 0)
        {
            product.CreatedAt = DateTime.UtcNow;
            _context.Products.Add(product);
            TempData["Success"] = $"Produto \"{product.Name}\" cadastrado com sucesso!";
        }
        else
        {
            var existing = await _context.Products.FindAsync(product.Id);
            if (existing == null)
                return NotFound();

            existing.Name = product.Name;
            existing.Category = product.Category;
            existing.Badge = product.Badge;
            existing.Price = product.Price;
            existing.Description = product.Description;
            existing.ImageUrl = product.ImageUrl;
            existing.Stock = product.Stock;
            TempData["Success"] = $"Produto \"{product.Name}\" atualizado com sucesso!";
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product != null)
        {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Produto \"{product.Name}\" excluído.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateOrderStatus(int id, string status)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order != null && !string.IsNullOrWhiteSpace(status))
        {
            order.Status = status;
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Status do pedido #{order.Id} atualizado para {status}.";
        }

        return RedirectToAction(nameof(Index));
    }
}
