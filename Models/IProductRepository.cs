using System;
using Uppfinnaren.Controllers;

namespace Uppfinnaren.Models;

//Ett interface som säger till "subklasser" vad de ska innehålla
public interface IProductRepository
{
    //En lista över alla produkter
    IEnumerable<Product> AllProducts { get; }

    //En metod för att hitta rätt produkter med hjälp av produktens kategori
    IEnumerable<Product> GetProductByCategory(string category);

    //En metod för att hitta en produkt med hjälp av produktens productId
    Product? GetProductById(string productId);
}
