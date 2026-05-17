using dutdibi.Data;
using dutdibi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure.Internal;

namespace dutdibi.Controllers;

[Authorize(Roles = "Admin")]
public class SliderController : Controller
{
    private readonly DataContext _context;
    public SliderController(DataContext context)
    {
        _context = context;
    }
    public async Task<ActionResult> Index()
    {
        var slider = await _context.Sliders.ToListAsync();
        return View(slider);
    }
    public async Task<ActionResult> Create()
    {
        return View();
    }
    [HttpPost]
    public async Task<ActionResult> Create(SliderCreateModel model)
    {
        // model.CityImage burada IFormFile olduğu için FileName ve CopyToAsync artık çalışacak
        if (ModelState.IsValid && model.Image != null)
        {
            var extension = Path.GetExtension(model.Image.FileName);
            var filename = string.Format($"{Guid.NewGuid()}{extension}");
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", filename);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await model.Image.CopyToAsync(stream); // Hata burada düzelecek
            }

            var entity = new Slider
            {

                Name = model.Name,
                Description = model.Description,
                IsAvailable = model.IsAvailable,
                Image = filename // Veritabanına dosya adını (string) yazıyoruz
            };

            _context.Sliders.Add(entity);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        return View(model);
    }
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var slider = await _context.Sliders
            .FirstOrDefaultAsync(m => m.Id == id);

        if (slider == null) return NotFound();

        return View(slider);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var slider = await _context.Sliders.FindAsync(id);
        if (slider != null)
        {
            if (string.IsNullOrEmpty(slider.Image))
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", slider.Image);

                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }
            _context.Sliders.Remove(slider);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
    public async Task<ActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }
        var slider = await _context.Sliders.FindAsync(id);
        ViewBag.CurrentImage = slider!.Image;
        if (slider == null)
        {
            return NotFound();
        }
        var model = new SliderEditModel
        {
            Description = slider.Description,
            Id = slider.Id,
            IsAvailable = slider.IsAvailable,
            Name = slider.Name
        };

        return View(model);
    }
    [HttpPost]
    public async Task<ActionResult> Edit(int? id, SliderEditModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }
        var slider = await _context.Sliders.FindAsync(id);
        if (slider == null)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            slider.Name = model.Name;
            slider.Description = model.Description;
            slider.IsAvailable = model.IsAvailable;

            if (model.Image != null)
            {
                var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", slider.Image);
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
                slider.Image = filename;
            }
            _context.Update(slider);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }


        return View(model);
    }

}
