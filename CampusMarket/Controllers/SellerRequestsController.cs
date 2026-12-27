using CampusMarket.Data;
using CampusMarket.Models;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusMarket.Controllers;

[Authorize] // utilizatorii neautentificati nu pot intra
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
    [Authorize(Roles = "User")]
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
    [Authorize(Roles = "User")]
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

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Manage()
    {
        var requests = await _db.SellerRequests
            .Include(r => r.User)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        return View(requests);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id, string? adminFeedback)
    {
        var request = await _db.SellerRequests
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.SellerRequestId == id);

        if (request == null)
        {
            return NotFound();
        }

        if (request.Status != SellerRequestApprovalStatus.InAsteptare)
        {
            TempData["Error"] = "Aceasta cerere a fost deja procesata.";
            return RedirectToAction(nameof(Manage));
        }

        var targetUser = await _userManager.FindByIdAsync(request.UserId);
        if (targetUser == null)
        {
            TempData["Error"] = "Utilizatorul asociat cererii nu mai exista.";
            return RedirectToAction(nameof(Manage));
        }

        //verificam ca utilizatorul sa nu fie seller deja
        if (!await _userManager.IsInRoleAsync(targetUser, "Seller"))
        {
            var roleResult = await _userManager.AddToRoleAsync(targetUser, "Seller");
            if (!roleResult.Succeeded)
            {
                TempData["Error"] = "Nu s-a putut acorda rolul de vanzator.";
                return RedirectToAction(nameof(Manage));
            }
        }

        // modificam datele din request
        request.Status = SellerRequestApprovalStatus.Aprobat;
        request.ReviewedAt = DateTime.UtcNow;
        request.AdminFeedback = string.IsNullOrWhiteSpace(adminFeedback) ? null : adminFeedback.Trim();

        try
        {
            await _db.SaveChangesAsync(); // salvam modificarile
            TempData["Message"] = $"Cererea utilizatorului {targetUser.Email} a fost aprobata.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Nu s-a putut salva aprobarea cererii.";
        }

        return RedirectToAction(nameof(Manage));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string? adminFeedback)
    {
        var request = await _db.SellerRequests
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.SellerRequestId == id);

        if (request == null)
        {
            return NotFound();
        }

        if (request.Status != SellerRequestApprovalStatus.InAsteptare)
        {
            TempData["Error"] = "Aceasta cerere a fost deja procesata";
            return RedirectToAction(nameof(Manage));
        }

        request.Status = SellerRequestApprovalStatus.Respins;
        request.ReviewedAt = DateTime.UtcNow;
        request.AdminFeedback = string.IsNullOrWhiteSpace(adminFeedback) ? null : adminFeedback.Trim();

        try
        {
            await _db.SaveChangesAsync();
            TempData["Message"] = $"Cererea utilizatorului {request.User?.Email} a fost respinsa.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Nu s-a putut salva respingerea cererii.";
        }

        return RedirectToAction(nameof(Manage));
    }
}