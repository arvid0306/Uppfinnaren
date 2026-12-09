using System;

namespace Uppfinnaren.Models;

//En model som skapar nya statiska objekt som sedan används på sidan. Dessa används eftersom projektet inte är kopplad til en databas
public class MockProductRepository : IProductRepository
{

    public IEnumerable<Product> AllProducts =>
    //Skapar en ny lista innehållande följande produkter som också skapas samtidigt som listan skapas
    new List<Product>
    {
        new Product { Name = "Ekpall", Description = "Detta är en ekpall gjord av björk. Väldigt unikt!", ProductId = "ekpall"},
        new Product { Name = "Björkbord", Description = "Detta är ett bord gjort av björk.", ProductId = "bjorkbord"},
        new Product { Name = "Körsbärsstol", Description = "Detta är en körsbärsstol gjord av körsbärsträd. Luktar cherry!", ProductId = "korsbarsstol"},
        new Product { Name = "Bokbok", Description = "Detta är en bok gjord av bok. Förvirrande va?", ProductId = "bokbok"},
        new Product { Name = "Bänk", Description = "Detta är en bänk gjord av tre stockar.", ProductId = "bank"},
        new Product { Name = "Byrå", Description = "Detta är en byrå gjord av en gammal tall.", ProductId = "byra"},
        new Product { Name = "Kulmaskin", Description = "Detta är en lite manick som transporterar kulor.", ProductId = "marble"},
        new Product { Name = "Lampa", Description = "Detta är en lampa jag gjort av en gammal ek.", ProductId = "lampa"},
        new Product { Name = "Hylla", Description = "Denna hylla är väldigt praktisk.", ProductId = "hylla"}

    };

    //En metod för att returnera rätt produkt genom att hitta rätt produkt med productId
    public Product? GetProductById(string productId)
    {
        return AllProducts.FirstOrDefault(p => p.ProductId == productId);
    }
}
