using CampusMarket.Data;
using CampusMarket.Models;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusMarket.Controllers;

[Authorize]
public class CartController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public CartController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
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

        var cartItems = await _db.CartItems
            .Include(ci => ci.Listing)
                .ThenInclude(l => l!.Category)
            .Where(ci => ci.UserId == userId)
            .OrderBy(ci => ci.CartItemId)
            .ToListAsync();

        return View(cartItems);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int listingId, int quantity = 1)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
        {
            return Challenge();
        }

        var listing = await _db.Listings
            .FirstOrDefaultAsync(l => l.ListingId == listingId
                                      && l.ApprovalStatus == ListingApprovalStatus.Aprobat); // listing ul trebuie sa fie aprobat

        if (listing == null)
        {
            return NotFound();
        }

        // vanzatorul nu isi poate adauga propriile produse in cos
        if (listing.UserId == userId)
        {
            TempData["Error"] = "Nu poti adauga in cos propriile produse.";
            return RedirectToAction("Details", "Listings", new { id = listingId });
        }

        if (listing.Stock <= 0)
        {
            TempData["Error"] = "Produsul nu mai este disponibil.";
            return RedirectToAction("Details", "Listings", new { id = listingId });
        }

        if (quantity < 1)
        {
            TempData["Error"] = "Cantitatea trebuie sa fie cel putin 1.";
            return RedirectToAction("Details", "Listings", new { id = listingId });
        }

        // verificam daca exista deja in cart
        var existingItem = await _db.CartItems
            .FirstOrDefaultAsync(ci => ci.UserId == userId && ci.ListingId == listingId);
        
        // daca exista deja,crestem cantitatea
        var newQuantity = existingItem != null ? existingItem.Quantity + quantity : quantity;

        if (newQuantity > listing.Stock)
        {
            TempData["Error"] = existingItem != null
                ? $"Nu poti depasi stocul disponibil ({listing.Stock} buc.). Ai deja {existingItem.Quantity} buc. in cos."
                : $"Cantitatea nu poate depasi stocul disponibil ({listing.Stock} buc.).";
            return RedirectToAction("Details", "Listings", new { id = listingId });
        }

        try
        {
            if (existingItem != null)
            {
                existingItem.Quantity = newQuantity;
            }
            else
            {
                var cartItem = new CartItem
                {
                    UserId = userId,
                    ListingId = listingId,
                    Quantity = quantity
                };
                _db.CartItems.Add(cartItem);
            }

            await _db.SaveChangesAsync();
            TempData["Message"] = $"Produsul \"{listing.Title}\" a fost adaugat in cos.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Nu s-a putut adauga produsul in cos. Incearca din nou.";
            return RedirectToAction("Details", "Listings", new { id = listingId });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateQuantity(int cartItemId, int quantity)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
        {
            return Challenge();
        }

        var cartItem = await _db.CartItems
            .Include(ci => ci.Listing)
            .FirstOrDefaultAsync(ci => ci.CartItemId == cartItemId && ci.UserId == userId);

        if (cartItem == null)
        {
            return NotFound();
        }

        if (cartItem.Listing == null
            || cartItem.Listing.ApprovalStatus != ListingApprovalStatus.Aprobat
            || cartItem.Listing.Stock <= 0)
        {
            TempData["Error"] = "Produsul nu mai este disponibil.";
            return RedirectToAction(nameof(Index));
        }

        if (quantity < 1)
        {
            TempData["Error"] = "Cantitatea trebuie sa fie cel putin 1.";
            return RedirectToAction(nameof(Index));
        }

        if (quantity > cartItem.Listing.Stock)
        {
            TempData["Error"] = $"Cantitatea nu poate depasi stocul disponibil ({cartItem.Listing.Stock} buc.).";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            cartItem.Quantity = quantity;
            await _db.SaveChangesAsync();
            TempData["Message"] = "Cantitatea a fost actualizata.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Nu s-a putut actualiza cantitatea.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int cartItemId)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
        {
            return Challenge();
        }

        var cartItem = await _db.CartItems
            .FirstOrDefaultAsync(ci => ci.CartItemId == cartItemId && ci.UserId == userId);

        if (cartItem == null)
        {
            return NotFound();
        }

        try
        {
            _db.CartItems.Remove(cartItem);
            await _db.SaveChangesAsync();
            TempData["Message"] = "Produsul a fost eliminat din cos.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Nu s-a putut elimina produsul din cos.";
        }

        return RedirectToAction(nameof(Index));
    }
}