using System;
using Microsoft.AspNetCore.Mvc;

namespace Uppfinnaren.Controllers;

//En kontroller som sköter förfrågningarna för kontaktsidan
public class ContactController : Controller
{

    //Visar indexsidan för kontaktsidan
    public IActionResult Index()
    {
        return View();
    }
}
