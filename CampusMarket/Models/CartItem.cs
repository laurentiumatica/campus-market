using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace CampusMarket.Models;

[Index(nameof(UserId), nameof(ListingId), IsUnique = true)] 
// index unic,compus din cheile externe UserId si ListingId
public class CartItem
{
    [Key] public int CartItemId { get; set; }

    [Required] public string UserId { get; set; } = string.Empty; 
    // UserId e un GUID stocat ca text

    public int ListingId { get; set; }

    [Range(1, 9999, ErrorMessage = "Cantitatea trebuie sa fie cel putin 1.")]
    public int Quantity { get; set; } = 1;

    public ApplicationUser? User { get; set; }

    public Listing? Listing { get; set; }
}