using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RitmoSport.Data;
using RitmoSport.Models;

namespace RitmoSport.Controllers;

public class CartController : Controller
{
    private const string CartSessionKey = "RitmoSport_Cart";
    private readonly AppDbContext _context;

    public CartController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult GetCart()
    {
        var cart = LoadCart();
        return Json(new
        {
            items = cart,
            count = cart.Sum(i => i.Quantity),
            total = cart.Sum(i => i.UnitPrice * i.Quantity)
        });
    }

    [HttpPost]
    public async Task<IActionResult> Add(int productId)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product == null)
            return NotFound(new { message = "Produto não encontrado." });

        var cart = LoadCart();
        var existing = cart.FirstOrDefault(i => i.ProductId == productId);
        if (existing != null)
        {
            existing.Quantity++;
        }
        else
        {
            cart.Add(new CartItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = product.Price,
                ImageUrl = product.ImageUrl,
                Quantity = 1
            });
        }

        SaveCart(cart);
        return Json(new
        {
            message = $"{product.Name} adicionado à sacola.",
            items = cart,
            count = cart.Sum(i => i.Quantity),
            total = cart.Sum(i => i.UnitPrice * i.Quantity)
        });
    }

    [HttpPost]
    public IActionResult UpdateQuantity(int productId, int delta)
    {
        var cart = LoadCart();
        var item = cart.FirstOrDefault(i => i.ProductId == productId);
        if (item != null)
        {
            item.Quantity += delta;
            if (item.Quantity <= 0)
                cart.Remove(item);
            SaveCart(cart);
        }

        return Json(new
        {
            items = cart,
            count = cart.Sum(i => i.Quantity),
            total = cart.Sum(i => i.UnitPrice * i.Quantity)
        });
    }

    [HttpPost]
    public IActionResult Remove(int productId)
    {
        var cart = LoadCart();
        cart.RemoveAll(i => i.ProductId == productId);
        SaveCart(cart);

        return Json(new
        {
            items = cart,
            count = cart.Sum(i => i.Quantity),
            total = cart.Sum(i => i.UnitPrice * i.Quantity)
        });
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(string? shippingAddress)
    {
        var cart = LoadCart();
        if (!cart.Any())
        {
            TempData["Error"] = "Sua sacola está vazia.";
            return RedirectToAction("Index", "Home");
        }

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
            return RedirectToAction("Login", "Account");

        var address = !string.IsNullOrWhiteSpace(shippingAddress)
            ? shippingAddress.Trim()
            : (user.Address ?? "Endereço não informado");

        var order = new Order
        {
            UserId = user.Id,
            CustomerName = user.Name,
            CustomerEmail = user.Email,
            ShippingAddress = address,
            Total = cart.Sum(i => i.UnitPrice * i.Quantity),
            Status = "Confirmado",
            Items = cart.Select(i => new OrderItem
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity
            }).ToList()
        };

        _context.Orders.Add(order);

        foreach (var item in cart)
        {
            var product = await _context.Products.FindAsync(item.ProductId);
            if (product != null && product.Stock >= item.Quantity)
            {
                product.Stock -= item.Quantity;
            }
        }

        await _context.SaveChangesAsync();
        SaveCart(new List<CartItem>());

        TempData["Success"] = $"Pedido #{order.Id} confirmado com sucesso! Obrigado por comprar na RitmoSport.";
        return RedirectToAction("Orders", "Account");
    }

    private List<CartItem> LoadCart()
    {
        var json = HttpContext.Session.GetString(CartSessionKey);
        if (string.IsNullOrEmpty(json))
            return new List<CartItem>();

        return JsonSerializer.Deserialize<List<CartItem>>(json) ?? new List<CartItem>();
    }

    private void SaveCart(List<CartItem> cart)
    {
        HttpContext.Session.SetString(CartSessionKey, JsonSerializer.Serialize(cart));
    }
}
