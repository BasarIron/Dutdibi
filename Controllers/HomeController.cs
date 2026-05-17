using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using dutdibi.Models;
using dutdibi.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace dutdibi.Controllers;

public class HomeController : Controller
{
    private readonly DataContext _context;
    public HomeController(DataContext context)
    {
        _context = context;
    }
    public async Task<ActionResult> Index()
    {
        var model = new HomeViewModel
        {
            Categories = await _context.Categories.Take(6).ToListAsync(),
            Products = await _context.Products.Take(4).ToListAsync(),
            Sliders = await _context.Sliders.Take(4).ToListAsync()
        };

        return View(model);
    }

}
