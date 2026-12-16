using CampusMarket.Data;
using CampusMarket.Models;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusMarket.Controllers;

[Authorize(Roles = "User")] // doar utilizatorii logati pot cere rolul de vanzator
public class SellerRequestsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public SellerRequestsController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);

        var requests = await _db.SellerRequests
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        ViewBag.IsSeller = User.IsInRole("Seller");
        ViewBag.HasPending = requests.Any(r => r.Status == SellerRequestApprovalStatus.InAsteptare);

        return View(requests);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create()
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
        {
            return Challenge();
        }

        if (User.IsInRole("Seller"))
        {
            TempData["Error"] = "Esti deja vanzator.";
            return RedirectToAction(nameof(Index));
        }

        // regula se verifica pe server, nu doar prin ascunderea butonului
        var hasPending = await _db.SellerRequests
            .AnyAsync(r => r.UserId == userId && r.Status == SellerRequestApprovalStatus.InAsteptare);

        if (hasPending)
        {
            TempData["Error"] = "Ai deja o cerere in asteptare.";
            return RedirectToAction(nameof(Index));
        }

        var request = new SellerRequest
        {
            UserId = userId,
            Status = SellerRequestApprovalStatus.InAsteptare
        };

        try
        {
            _db.SellerRequests.Add(request);
            await _db.SaveChangesAsync();
            TempData["Message"] = "Cererea a fost trimisa.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Nu s-a putut trimite cererea. Incearca din nou.";
        }

        return RedirectToAction(nameof(Index));
    }
}