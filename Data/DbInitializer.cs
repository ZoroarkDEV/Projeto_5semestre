using Microsoft.AspNetCore.Identity;
using RitmoSport.Models;

namespace RitmoSport.Data;

public static class DbInitializer
{
    public static void Initialize(AppDbContext context)
    {
        context.Database.EnsureCreated();

        var hasher = new PasswordHasher<User>();

        if (!context.Users.Any())
        {
            var admin = new User
            {
                Name = "Administrador RitmoSport",
                Email = "admin@ritmosport.com",
                Role = "Admin",
                Phone = "(11) 99999-0000",
                Address = "Av. Paulista, 1000 - São Paulo, SP"
            };
            admin.PasswordHash = hasher.HashPassword(admin, "123456");

            var client = new User
            {
                Name = "Cliente Demonstração",
                Email = "cliente@ritmosport.com",
                Role = "Client",
                Phone = "(11) 98888-1111",
                Address = "Rua Augusta, 500 - São Paulo, SP"
            };
            client.PasswordHash = hasher.HashPassword(client, "123456");

            context.Users.AddRange(admin, client);
            context.SaveChanges();
        }

        if (!context.Products.Any())
        {
            context.Products.AddRange(
                new Product
                {
                    Name = "Camiseta DryFit Aero",
                    Category = "Camisetas",
                    Badge = "Mais vendido",
                    Price = 119.90m,
                    Description = "Tecido ultraleve com microperfurações para máxima ventilação em treinos intensos.",
                    ImageUrl = "/assets/product-shirt.jpg",
                    Stock = 25
                },
                new Product
                {
                    Name = "Short Runner 5\"",
                    Category = "Shorts",
                    Badge = "Novo",
                    Price = 139.90m,
                    Description = "Modelagem anatômica com bolso interno para chave e tecido de secagem rápida.",
                    ImageUrl = "/assets/product-short.jpg",
                    Stock = 18
                },
                new Product
                {
                    Name = "Legging Compressão Pro",
                    Category = "Leggings",
                    Badge = "Mais vendido",
                    Price = 189.90m,
                    Description = "Cós alto anatômico e compressão graduada que acompanha cada movimento.",
                    ImageUrl = "/assets/product-legging.jpg",
                    Stock = 20
                },
                new Product
                {
                    Name = "Jaqueta Corta-Vento Pulse",
                    Category = "Jaquetas",
                    Badge = "Promoção",
                    Price = 259.90m,
                    Description = "Proteção contra vento e garoa leve com detalhes refletivos para corrida noturna.",
                    ImageUrl = "/assets/product-jacket.jpg",
                    Stock = 12
                },
                new Product
                {
                    Name = "Garrafa Térmica Ritmo 750ml",
                    Category = "Acessórios",
                    Badge = null,
                    Price = 89.90m,
                    Description = "Aço inoxidável com parede dupla que mantém sua bebida gelada por até 24h.",
                    ImageUrl = "/assets/product-bottle.jpg",
                    Stock = 40
                },
                new Product
                {
                    Name = "Boné Performance Mesh",
                    Category = "Acessórios",
                    Badge = "Novo",
                    Price = 79.90m,
                    Description = "Painéis laterais respiráveis e aba curva leve para treinos sob o sol.",
                    ImageUrl = "/assets/product-cap.jpg",
                    Stock = 30
                }
            );
            context.SaveChanges();
        }
    }
}
