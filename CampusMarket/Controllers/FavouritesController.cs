using CampusMarket.Data;
using CampusMarket.Models;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusMarket.Controllers;

[Authorize]
public class FavouritesController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public FavouritesController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
        {
            return Challenge();
        }

        var favourites = await _db.Favourites
            .Include(f => f.Listing)
                .ThenInclude(l => l!.Category)
            .Where(f => f.UserId == userId)
            .OrderByDescending(f => f.AddedAt)
            .ToListAsync();

        return View(favourites);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int listingId)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
        {
            return Challenge();
        }

        var listing = await _db.Listings
            .FirstOrDefaultAsync(l => l.ListingId == listingId
                                      && l.ApprovalStatus == ListingApprovalStatus.Aprobat);

        if (listing == null)
        {
            return NotFound();
        }

        // verificam pe server daca anuntul exista deja in favoritele utilizatorului
        var alreadyExists = await _db.Favourites
            .AnyAsync(f => f.UserId == userId && f.ListingId == listingId);

        if (alreadyExists)
        {
            TempData["Message"] = "Anuntul se afla deja in lista de favorite.";
            return RedirectToAction("Details", "Listings", new { id = listingId });
        }

        var favourite = new Favourite
        {
            UserId = userId,
            ListingId = listingId
        };

        try
        {
            _db.Favourites.Add(favourite);
            await _db.SaveChangesAsync();
            TempData["Message"] = $"Anuntul \"{listing.Title}\" a fost adaugat la favorite.";
        }
        catch (DbUpdateException)
        {
            // protectie suplimentara daca doua cereri simultane lovesc indexul unic din SQL
            TempData["Message"] = "Anuntul se afla deja in lista de favorite.";
        }

        return RedirectToAction("Details", "Listings", new { id = listingId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int listingId, bool returnToDetails = false)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
        {
            return Challenge();
        }

        var favorite = await _db.Favourites
            .FirstOrDefaultAsync(f => f.UserId == userId && f.ListingId == listingId);

        if (favorite == null)
        {
            return NotFound();
        }

        try
        {
            _db.Favourites.Remove(favorite);
            await _db.SaveChangesAsync();
            TempData["Message"] = "Anuntul a fost eliminat din lista de favorite.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Nu s-a putut elimina anuntul din lista de favorite.";
        }

        // flag ul va fi true daca eliminam de la favorite din /Listings/Details
        if (returnToDetails)
        {
            return RedirectToAction("Details", "Listings", new { id = listingId });
        }

        return RedirectToAction(nameof(Index));
    }
}