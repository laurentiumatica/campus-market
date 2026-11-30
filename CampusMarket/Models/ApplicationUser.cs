using Microsoft.AspNetCore.Identity;

using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusMarket.Models;

public class ApplicationUser : IdentityUser
{
    [Required] public string FirstName { get; set; } = string.Empty;
    [Required] public string LastName { get; set; } =  string.Empty;
    [NotMapped] public string FullName => $"{FirstName} {LastName}".Trim(); // nu salvam in baza de date,poate fi afisat in view uri
    public bool IsActive { get; set; } = true;
}