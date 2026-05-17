using dutdibi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace dutdibi.Controllers;

[Authorize(Roles = "Admin")]
public class UserController : Controller
{
    private UserManager<AppUser> _userManager;
    private RoleManager<AppRole> _roleManager;
    public UserController(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }
    public ActionResult Index()
    {
        return View(_userManager.Users);
    }
    public ActionResult Create()
    {
        return View();
    }
    [HttpPost]
    public async Task<ActionResult> Create(UserCreateModel model)
    {
        if (ModelState.IsValid)
        {
            var user = new AppUser { AdSoyad = model.AdSoyad, Email = model.Email, UserName = model.Email };
            var result = await _userManager.CreateAsync(user);
            if (result.Succeeded)
            {
                return RedirectToAction("Index");
            }
            foreach (var err in result.Errors)
            {
                ModelState.AddModelError("", err.Description);
            }
        }
        return View(model);
    }
    public async Task<ActionResult> Edit(string id)
    {
        var entity = await _userManager.FindByIdAsync(id);
        if (entity != null)
        {
            ViewBag.Roles = await _roleManager.Roles.Select(i => i.Name).ToListAsync();
            var user = new UserEditModel
            {
                AdSoyad = entity.AdSoyad,
                Email = entity.Email!,
                Id = entity.Id,
                SelectedRoles = await _userManager.GetRolesAsync(entity)
            };
            return View(user);

        }
        return RedirectToAction("Index");
    }
    [HttpPost]
    public async Task<ActionResult> Edit(string id, UserEditModel model)
    {
        if (ModelState.IsValid)
        {
            var entity = await _userManager.FindByIdAsync(id);

            if (entity != null)
            {
                entity.AdSoyad = model.AdSoyad;
                entity.Email = model.Email;

                var result = await _userManager.UpdateAsync(entity);
                if (result.Succeeded && !string.IsNullOrEmpty(model.Password))
                {
                    //parola guncelleme
                    await _userManager.RemovePasswordAsync(entity);
                    await _userManager.AddPasswordAsync(entity, model.Password);

                }
                if (result.Succeeded)
                {
                    await _userManager.RemoveFromRolesAsync(entity, await _userManager.GetRolesAsync(entity));

                    if (model.SelectedRoles != null)
                    {
                        await _userManager.AddToRolesAsync(entity, model.SelectedRoles);
                    }
                    return RedirectToAction("Index");
                }
                foreach (var err in result.Errors)
                {
                    ModelState.AddModelError("", err.Description);
                }
            }

        }
        return View(model);
    }

}