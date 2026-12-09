using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Uppfinnaren.Models;

namespace Uppfinnaren.Controllers;

//En kontroller som sköter förfrågningarna för menysidan
public class HomeController : Controller
{
    //Visar indexsidan för menysidan
    public IActionResult Index()
    {
        return View();
    }

    //Sköter visningen av errorsidan
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
