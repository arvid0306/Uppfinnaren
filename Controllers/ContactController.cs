using System;
using Microsoft.AspNetCore.Mvc;

namespace Uppfinnaren.Controllers;

public class ContactController : Controller
{


    public IActionResult Index()
    {
        return View();
    }
}
