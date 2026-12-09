using System;

namespace Uppfinnaren.Models;

public class MockProductRepository : IProductRepository
{

    public IEnumerable<Product> AllProducts =>
    new List<Product>
    {
        new Product { Name = "Ekpall", Description = "Detta är en ekpall gjord av björk. Väldigt unikt!", ProductId = "ekpall"},
        new Product { Name = "Björkbord", Description = "Detta är ett bord gjort av björk. Kanske inte var så smart!?", ProductId = "bjorkbord"},
        new Product { Name = "Körsbärsstol", Description = "Detta är en körsbärsstol gjord av körsbärsträd. Luktar cherry!", ProductId = "korsbarsstol"},
        new Product { Name = "Bokbok", Description = "Detta är en bok gjord av bok. Förvirrande va?", ProductId = "bokbok"},
        new Product { Name = "Bänk", Description = "Detta är en bok gjord av bok. Förvirrande va?", ProductId = "bank"},
        new Product { Name = "Byrå", Description = "Detta är en bok gjord av bok. Förvirrande va?", ProductId = "byra"},
        new Product { Name = "Kulmaskin", Description = "Detta är en bok gjord av bok. Förvirrande va?", ProductId = "marble"},
        new Product { Name = "Lampa", Description = "Detta är en bok gjord av bok. Förvirrande va?", ProductId = "lampa"},
        new Product { Name = "Hylla", Description = "Detta är en bok gjord av bok. Förvirrande va?", ProductId = "hylla"}

    };

    public Product? GetProductById(string productName) => AllProducts.FirstOrDefault(p => p.ProductId == productName);
}
