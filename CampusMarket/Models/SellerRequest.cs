using System.ComponentModel.DataAnnotations;

using CampusMarket.Models;

using Microsoft.EntityFrameworkCore;

public enum SellerRequestApprovalStatus //enum pentru statusul de aprobare al request-ului
{
    InAsteptare = 0,
    Aprobat = 1,
    Respins = 2
}

public class SellerRequest
{
    [Key] public int SellerRequestId { get; set; }
    [Required] public string UserId { get; set; } = string.Empty;
    [Required] public SellerRequestApprovalStatus Status { get; set; }
    [Required] public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReviewedAt { get; set; } = null;
    public string? AdminFeedback { get; set; } = null;

    public ApplicationUser User { get; set; }
}