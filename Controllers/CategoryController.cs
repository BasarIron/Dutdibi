using dutdibi.Data;
using dutdibi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dutdibi.Controllers;


public class CategoryController : Controller
{
    private readonly DataContext _context;
    public CategoryController(DataContext context)
    {
        _context = context;
    }
    public async Task<ActionResult> Index()
    {
        var category = await _context.Categories.ToListAsync();
        return View(category);
    }
    [Authorize(Roles = "Admin")]
    public ActionResult Create()
    {
        return View();
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Create(CategoryCreateModel model)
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
            var entity = new Category
            {
                Name = model.Name,
                Description = model.Description,
                IsActive = model.IsActive,
                Image = filename
            };

            _context.Categories.Add(entity);
            await _context.SaveChangesAsync();
            return RedirectToAction("AdminIndex");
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
        var category = await _context.Categories.FindAsync(id);
        if (category == null)
        {
            return NotFound();
        }
        return View(category);
    }
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> DeleteConfirmed(int? id, CategoryCreateModel model)
    {
        var category = await _context.Categories.FindAsync(id);

        if (id != null && category != null)
        {
            if (string.IsNullOrEmpty(category.Image))
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", category.Image);

                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

        }
        return RedirectToAction("AdminIndex");
    }
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }
        var category = await _context.Categories.FindAsync(id);
        ViewBag.CurrentImage = category!.Image;
        if (category == null)
        {
            return NotFound();
        }
        var model = new CategoryEditModel
        {
            Description = category.Description,
            IsActive = category.IsActive,
            Name = category.Name,
            ExistingImage = category.Image
        };
        return View(model);
    }
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Edit(int? id, CategoryEditModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }
        var category = await _context.Categories.FindAsync(id);
        if (category == null)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            category.Description = model.Description;
            category.Name = model.Name;
            category.IsActive = model.IsActive;
            if (model.Image != null)
            {
                var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", category.Image);
                if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);

                // 2. Yeni resmi kaydet
                var extension = Path.GetExtension(model.Image.FileName);
                var filename = $"{Guid.NewGuid()}{extension}";
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", filename);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await model.Image.CopyToAsync(stream);
                }

                // 3. Yeni dosya adını veritabanı alanına yaz
                category.Image = filename;
            }
            else
            {
                // Eğer yeni bir resim yüklenmediyse, mevcut resmi koru
                category.Image = model.ExistingImage!;
            }
            _context.Update(category);
            await _context.SaveChangesAsync();
            return RedirectToAction("AdminIndex");
        }
        return View(model);
    }

    public async Task<ActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }
        var details = await _context.Categories.Include(i => i.Products).FirstOrDefaultAsync(i => i.Id == id);
        if (details == null)
        {
            return NotFound();
        }
        ViewBag.AllCategories = await _context.Categories.ToListAsync();
        return View(details);
    }
    public async Task<ActionResult> AdminIndex()
    {

        var category = await _context.Categories.ToListAsync();
        return View(category);
    }
}
