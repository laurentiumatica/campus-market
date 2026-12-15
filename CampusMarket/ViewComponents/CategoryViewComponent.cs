using CampusMarket.Data;
using CampusMarket.Models;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusMarket.ViewComponents;

public class CategoryViewComponent : ViewComponent
{
    private readonly ApplicationDbContext _db; 
    
    public CategoryViewComponent(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IViewComponentResult> InvokeAsync() // avem nevoie sa vedem doar care sunt categoriile, nu si care sunt obiectele etichetate cu acea cateogire, deci facem o metoda async si renuntam la include
    {
        var categories = await _db.Categories
            .OrderBy(c => c.Name)
            .ToListAsync();

        return View(categories);
    }
}