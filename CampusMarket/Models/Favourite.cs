using System.ComponentModel.DataAnnotations;

using Microsoft.EntityFrameworkCore;

namespace CampusMarket.Models;

[Index(nameof(UserId), nameof(ListingId), IsUnique = true)]
public class Favorite
{
    [Key] public int FavoriteId { get; set; }

    [Required] public string UserId { get; set; } = string.Empty;

    public int ListingId { get; set; }

    public DateTime AddedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser? User { get; set; }

    public Listing? Listing { get; set; }
}