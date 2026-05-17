using dutdibi.Data;
using dutdibi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dutdibi.Controllers;

public class ReservationController : Controller
{
    private readonly DataContext _context;
    public ReservationController(DataContext context)
    {
        _context = context;
    }
    public async Task<ActionResult> Index()
    {
        var reservations = await _context.Reservations.ToListAsync();
        return View(reservations);
    }
    public async Task<ActionResult> Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult> Create(Reservation model)
    {

        if (ModelState.IsValid)
        {
            _context.Reservations.Add(model);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Rezervasyon talebiniz alındı. Sizinle iletişime geçeceğiz.";
            return RedirectToAction("Index", "Home");
        }

        return View(model);
    }

    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }
        var reservation = await _context.Reservations.FirstOrDefaultAsync(i => i.Id == id);
        if (reservation == null)
        {
            return NotFound();
        }
        return View(reservation);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(int? id, Reservation model)
    {
        var reservation = await _context.Reservations.FindAsync(id);
        if (reservation != null)
        {
            _context.Reservations.Remove(reservation);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction("Index");
    }
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> AdminIndex()
    {
        var reservations = await _context.Reservations.ToListAsync();
        return View(reservations);
    }
}
