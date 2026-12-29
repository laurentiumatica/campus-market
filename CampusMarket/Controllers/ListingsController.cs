using CampusMarket.Data;
using CampusMarket.Models;
using CampusMarket.Services;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CampusMarket.Controllers;

// catalogul e public, il vad si userii guest
public class ListingsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IImageStorage _imageStorage;
    private readonly UserManager<ApplicationUser> _userManager;

    public ListingsController(ApplicationDbContext db, IImageStorage imageStorage, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _imageStorage = imageStorage;
        _userManager = userManager;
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

        var userId = _userManager.GetUserId(User);
        ViewBag.IsFavourite = userId != null && await _db.Favourites
            .AnyAsync(f => f.UserId == userId && f.ListingId == id);
        // daca nu e vizitator neautentificat(userId != null)
        // verificam daca produsul se afla in favorite
        // (ne folosim de flag pentru a alterna butonul adauga/elimina favorite in view)

        return View(listing);
    }
    
    // GET: afiseaza formularul gol
    [Authorize(Roles = "Seller")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new ListingFormViewModel
        {
            Categories = await GetAllCategories()
        };

        return View(model);
    }

    // POST: primeste formularul completat
    [Authorize(Roles = "Seller")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ListingFormViewModel model)
    {
        // verificam extensia si marimea pozei
        if (model.Image != null)
        {
            var imageError = _imageStorage.ValidateImage(model.Image);
            if (imageError != null)
            {
                ModelState.AddModelError(nameof(model.Image), imageError);
            }
        }

        // categoria aleasa trebuie sa existe in baza de date
        if (model.CategoryId != null && !await _db.Categories.AnyAsync(c => c.CategoryId == model.CategoryId))
        {
            ModelState.AddModelError(nameof(model.CategoryId), "Categoria aleasa nu exista.");
        }

        if (!ModelState.IsValid)
        {
            // lista categoriilor nu vine din formular deci o completam din nou
            model.Categories = await GetAllCategories();
            return View(model);
        }

        // salvam poza pe disc si primim path-ul ei
        var imageUrl = await _imageStorage.SaveImageAsync(model.Image!);

        // construim anuntul pe server doar din campurile permise
        var listing = new Listing
        {
            Title = model.Title.Trim(),
            Description = model.Description.Trim(),
            Price = model.Price!.Value,
            Stock = model.Stock!.Value,
            Condition = model.Condition,
            CategoryId = model.CategoryId!.Value,
            ImageUrl = imageUrl,
            ApprovalStatus = ListingApprovalStatus.InAsteptare,
            UserId = _userManager.GetUserId(User)
        };

        _db.Listings.Add(listing);
        await _db.SaveChangesAsync();

        TempData["Message"] = "Anuntul a fost trimis spre aprobare. Va aparea in catalog dupa ce il aproba un administrator.";
        return RedirectToAction(nameof(Index));
    }

    // lista categoriilor pentru dropdown
    [NonAction]
    public async Task<IEnumerable<SelectListItem>> GetAllCategories()
    {
        return await _db.Categories
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem
            {
                Value = c.CategoryId.ToString(),
                Text = c.Name
            })
            .ToListAsync();
    }
}