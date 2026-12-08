using System;
using Uppfinnaren.Controllers;

namespace Uppfinnaren.Models;

public interface IProductRepository
{
    IEnumerable<Product> AllProducts { get; }
    Product? GetProductById(string productNameId);
}
