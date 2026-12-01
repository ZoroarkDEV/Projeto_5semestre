using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RitmoSport.Models;

public class Order
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    [Required]
    [StringLength(100)]
    public string CustomerName { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    public string CustomerEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "O endereço de entrega é obrigatório.")]
    [StringLength(250)]
    public string ShippingAddress { get; set; } = string.Empty;

    [Column(TypeName = "decimal(10,2)")]
    public decimal Total { get; set; }

    [StringLength(30)]
    public string Status { get; set; } = "Confirmado";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<OrderItem> Items { get; set; } = new();
}

public class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }
    public Order? Order { get; set; }

    public int ProductId { get; set; }

    [Required]
    [StringLength(100)]
    public string ProductName { get; set; } = string.Empty;

    [Column(TypeName = "decimal(10,2)")]
    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }
}
