using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using dutdibi.Models;

namespace dutdibi.Controllers;

public class TableController : Controller
{
    public ActionResult Index()
    {
        return View();
    }

}
