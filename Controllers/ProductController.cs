using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using dutdibi.Models;
using dutdibi.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;

namespace dutdibi.Controllers;

public class ProductController : Controller
{
    private readonly DataContext _context;
    public ProductController(DataContext context)
    {
        _context = context;
    }
    public async Task<ActionResult> Index()
    {
        var product = await _context.Products.Include(i => i.Category).ToListAsync();
        return View(product);
    }

    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Create()
    {
        var categories = await _context.Categories.ToListAsync();
        ViewBag.Categories = new SelectList(categories, "Id", "Name");
        return View();
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Create(ProductCreateModel model)
    {
        if (ModelState.IsValid && model.Image != null)
        {
            var extension = Path.GetExtension(model.Image.FileName);
            var filename = string.Format($"{Guid.NewGuid()}{extension}");
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", filename);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await model.Image.CopyToAsync(stream);
            }
            var entity = new Product
            {
                Name = model.Name,
                Description = model.Description,
                IsActive = model.IsActive,
                Image = filename,
                CategoryId = model.CategoryId,
                Price = model.Price

            };
            _context.Products.Add(entity);
            await _context.SaveChangesAsync();
            return RedirectToAction("AdminIndex");
        }
        var categories = await _context.Categories.ToListAsync();
        ViewBag.Categories = new SelectList(categories, "Id", "Name");
        return View(model);
    }
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }
        var product = await _context.Products.FindAsync(id);

        if (product == null)
        {
            return NotFound();
        }
        return View(product);
    }
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> DeleteConfirmed(int? id, ProductCreateModel model)
    {
        var product = await _context.Products.FindAsync(id);
        if (id != null && product != null)
        {
            if (string.IsNullOrEmpty(product.Image))
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", product.Image);

                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

        }
        return RedirectToAction("AdminIndex");
    }
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var product = await _context.Products.FindAsync(id);

        if (product == null) return NotFound();

        // Kategorileri doldur
        var categories = await _context.Categories.ToListAsync();
        ViewBag.Categories = new SelectList(categories, "Id", "Name", product.CategoryId);

        // ÖNEMLİ: Görsel adını hem ViewBag hem Model içine veriyoruz
        ViewBag.CurrentImage = product.Image;

        var model = new ProductEditModel
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            IsActive = product.IsActive,
            CategoryId = product.CategoryId,
            Price = product.Price,
            ExistingImage = product.Image // Burası HTML'deki hidden inputu besler
        };

        return View(model);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Edit(int? id, ProductEditModel model)
    {
        if (id != model.Id) return NotFound();

        var product = await _context.Products.FindAsync(id);
        if (product == null) return NotFound();

        if (ModelState.IsValid)
        {
            // Güncelleme İşlemleri
            product.Description = model.Description;
            product.IsActive = model.IsActive;
            product.Name = model.Name;
            product.Price = model.Price;
            product.CategoryId = model.CategoryId;

            if (model.Image != null)
            {
                // Eski resmi silme (Sadece resim gerçekten varsa)
                if (!string.IsNullOrEmpty(product.Image))
                {
                    var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", product.Image);
                    if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
                }

                var extension = Path.GetExtension(model.Image.FileName);
                var filename = $"{Guid.NewGuid()}{extension}";
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", filename);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await model.Image.CopyToAsync(stream);
                }
                product.Image = filename;
            }
            else
            {
                product.Image = model.ExistingImage!; // Eğer yeni resim yüklenmediyse, mevcut resmi koru
            }

            _context.Update(product);
            await _context.SaveChangesAsync();
            return RedirectToAction("AdminIndex");
        }

        // --- SORUN BURADAYDI ---
        // Eğer ModelState geçerli değilse, View'a dönmeden önce kategorileri TEKRAR doldurmalısın.
        var categories = await _context.Categories.ToListAsync();
        ViewBag.Categories = new SelectList(categories, "Id", "Name", model.CategoryId);
        ViewBag.CurrentImage = product.Image; // Resim önizlemesi için bunu da ekle

        return View(model);
    }
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> AdminIndex()
    {
        var product = await _context.Products.Include(i => i.Category).ToListAsync();
        return View(product);
    }
}
