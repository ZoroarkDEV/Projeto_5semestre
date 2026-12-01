using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RitmoSport.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome do produto é obrigatório.")]
    [StringLength(70, ErrorMessage = "O nome deve ter no máximo 70 caracteres.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "A categoria é obrigatória.")]
    [StringLength(40)]
    public string Category { get; set; } = "Camisetas";

    [StringLength(30)]
    public string? Badge { get; set; }

    [Required(ErrorMessage = "O preço é obrigatório.")]
    [Range(0.01, 99999.99, ErrorMessage = "O preço deve ser maior que zero.")]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "A descrição é obrigatória.")]
    [StringLength(180, ErrorMessage = "A descrição deve ter no máximo 180 caracteres.")]
    public string Description { get; set; } = string.Empty;

    [StringLength(500)]
    public string? ImageUrl { get; set; }

    [Range(0, 10000)]
    public int Stock { get; set; } = 20;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
