using System;
using System.Numerics;
using Microsoft.AspNetCore.Mvc;
using Uppfinnaren.Models;

namespace Uppfinnaren.Controllers;

//En kontroller som sköter förfrågningarna och hämtar den data och väljer den vy som ska visas på produktsidan
public class ProductController : Controller
{

    private readonly IProductRepository _productRepository;

    public ProductController(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    //Visar indexsidan med samtliga produkter
    public IActionResult Index()
    {
        return View(_productRepository.AllProducts);
    }
    //Visar infosidan med den produkt vars id har anropats med från _ProductListItem.cshtml
    public IActionResult Info(string id)
    {
        var product = _productRepository.GetProductById(id);
        return View(product);
    }
    //Visar kategorisidan för möbler
    public IActionResult Chair()
    {
        return View(_productRepository.AllProducts);
    }
}
