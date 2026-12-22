using CampusMarket.Data;
using CampusMarket.Models;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusMarket.Controllers;

// catalogul e public, il vad si userii guest
public class ListingsController : Controller
{
    private readonly ApplicationDbContext _db;

    public ListingsController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(int? categoryId)
    {
        // pornim de la anunturile aprobate
        IQueryable<Listing> listings = _db.Listings
            .Include(l => l.Category)
            .Where(l => l.ApprovalStatus == ListingApprovalStatus.Aprobat);

        // daca s-a ales o categorie din meniu pastram doar anunturile ei
        if (categoryId != null)
        {
            listings = listings.Where(l => l.CategoryId == categoryId);

            var category = await _db.Categories.FindAsync(categoryId);
            ViewBag.CategoryName = category?.Name;
        }

        // cele mai noi primele, dupa ordonam dupa id
        listings = listings
            .OrderByDescending(l => l.CreatedAt)
            .ThenBy(l => l.ListingId);
        
        int perPage = 6;
        int totalItems = await listings.CountAsync();
        int lastPage = (int)Math.Ceiling((double)totalItems / perPage);

        if (!int.TryParse(HttpContext.Request.Query["page"], out int currentPage) || currentPage < 1)
        {
            currentPage = 1;
        }

        if (lastPage > 0 && currentPage > lastPage)
        {
            currentPage = lastPage;
        }

        var offset = (currentPage - 1) * perPage;

        var paginatedListings = await listings
            .Skip(offset)
            .Take(perPage)
            .ToListAsync();

        ViewBag.lastPage = lastPage;
        ViewBag.CurrentPage = currentPage;
        
        if (categoryId != null)
        {
            ViewBag.PaginationBaseUrl = "/Listings/Index?categoryId=" + categoryId + "&page";
        }
        else
        {
            ViewBag.PaginationBaseUrl = "/Listings/Index?page";
        }

        return View(paginatedListings);
    }
    
    public async Task<IActionResult> Details(int id)
    {
        // cautam anuntul dupa id doar daca este aprobat
        var listing = await _db.Listings
            .Include(l => l.Category)
            .Include(l => l.User)
            .FirstOrDefaultAsync(l => l.ListingId == id
                                      && l.ApprovalStatus == ListingApprovalStatus.Aprobat);

        // anunt inexistent sau neaprobat da eroare 404
        if (listing == null)
        {
            return NotFound();
        }

        return View(listing);
    }
}