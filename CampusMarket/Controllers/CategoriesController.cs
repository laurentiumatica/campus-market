using CampusMarket.Data;
using CampusMarket.Models;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusMarket.Controllers;

[Authorize(Roles = "Admin")] // protejam toate actiunile din controller
// pot fi realizate doar de admin
public class CategoriesController : Controller
{
    private readonly ApplicationDbContext _db; 

    public CategoriesController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _db.Categories
            .Include(c => c.Listings)
            .OrderBy(c => c.Name)
            .ToListAsync();

        return View(categories);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name")] Category category)
    {
        var normalizedName = (category.Name ?? string.Empty).Trim();
        category.Name = normalizedName;

        if (string.IsNullOrEmpty(normalizedName))
        {
            if (ModelState[nameof(Category.Name)]?.Errors.Count == 0)
            {
                ModelState.AddModelError(nameof(Category.Name), "Numele categoriei este obligatoriu.");
            }
        }
        else
        {
            var exists = await _db.Categories
                .AnyAsync(c => c.Name.ToLower() == normalizedName.ToLower());

            if (exists)
            {
                ModelState.AddModelError(nameof(Category.Name), "Exista deja o categorie cu acest nume.");
            }
        }

        if (!ModelState.IsValid)
        {
            return View(category);
        }

        try
        {
            _db.Categories.Add(category);
            await _db.SaveChangesAsync();
            TempData["Message"] = $"Categoria \"{category.Name}\" a fost adaugata.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(nameof(Category.Name), "Nu s-a putut salva categoria. Verifica daca numele nu este deja folosit.");
            return View(category);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category == null)
        {
            return NotFound();
        }

        return View(category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("CategoryId,Name")] Category category)
    {
        if (id != category.CategoryId)
        {
            return NotFound();
        }

        var existingCategory = await _db.Categories.FindAsync(id);
        if (existingCategory == null)
        {
            return NotFound();
        }

        var normalizedName = (category.Name ?? string.Empty).Trim();
        category.Name = normalizedName;

        if (string.IsNullOrEmpty(normalizedName))
        {
            if (ModelState[nameof(Category.Name)]?.Errors.Count == 0)
            {
                ModelState.AddModelError(nameof(Category.Name), "Numele categoriei este obligatoriu.");
            }
        }
        else
        {
            var duplicate = await _db.Categories
                .AnyAsync(c => c.CategoryId != id && c.Name.ToLower() == normalizedName.ToLower());

            if (duplicate)
            {
                ModelState.AddModelError(nameof(Category.Name), "Exista deja o alta categorie cu acest nume.");
            }
        }

        if (!ModelState.IsValid)
        {
            return View(category);
        }

        try
        {
            existingCategory.Name = normalizedName;
            await _db.SaveChangesAsync();
            TempData["Message"] = $"Categoria a fost redenumita in \"{existingCategory.Name}\".";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(nameof(Category.Name), "Nu s-a putut actualiza categoria. Verifica daca numele nu este duplicat.");
            return View(category);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _db.Categories
            .Include(c => c.Listings)
            .FirstOrDefaultAsync(c => c.CategoryId == id);

        if (category == null)
        {
            return NotFound();
        }

        return View(category);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var category = await _db.Categories
            .Include(c => c.Listings)
            .FirstOrDefaultAsync(c => c.CategoryId == id);

        if (category == null)
        {
            return NotFound();
        }

        var deletedName = category.Name;
        var deletedListingsCount = category.Listings.Count;

        // stergerea categoriei sterge in cascada si anunturile asociate
        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();

        TempData["Message"] = $"Categoria \"{deletedName}\" si cele {deletedListingsCount} anunturi asociate au fost sterse.";
        return RedirectToAction(nameof(Index));
    }
}