using dutdibi.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dutdibi.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly DataContext _context;
    public AdminController(DataContext context)
    {
        _context = context;
    }
    public async Task<ActionResult> Index()
    {

        ViewBag.CategoryCount = await _context.Categories.CountAsync();
        ViewBag.ProductCount = await _context.Products.CountAsync();
        ViewBag.ActiveCount = await _context.Products.CountAsync(p => p.IsActive);
        return View();
    }
}