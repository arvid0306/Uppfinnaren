using System;
using Microsoft.AspNetCore.Mvc;
using Uppfinnaren.Models;

namespace Uppfinnaren.Controllers;

public class ProductController : Controller
{

    private readonly IProductRepository _productRepository;

    public ProductController(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public IActionResult Index()
    {
        return View(_productRepository.AllProducts);
    }
    public IActionResult Info(string id)
    {
        var product = _productRepository.GetProductById(id);
        return View(product);
    }
}
