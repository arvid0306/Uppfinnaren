using System;

namespace Uppfinnaren.Models;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _appDbContext;

    public ProductRepository (AppDbContext appDbContext)
    {
        this._appDbContext = appDbContext;
    }
    public IEnumerable<Product> AllProducts
    {
        get
        {
            return _appDbContext.Products;
        }
    }

    public IEnumerable<Product> GetProductByCategory(string category)
    {
        return _appDbContext.Products.Where(p => p.Category == category);
    }

    public Product? GetProductById(string productId)
    {
        return _appDbContext.Products.FirstOrDefault(p => p.ProductId == productId);
    }
}
