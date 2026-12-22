using System.ComponentModel.DataAnnotations;

using Microsoft.AspNetCore.Mvc.Rendering;

namespace CampusMarket.Models;

// clasa folosita doar de formularul de anunt
public class ListingFormViewModel
{
    [Required(ErrorMessage = "Titlul este obligatoriu.")]
    [StringLength(100, ErrorMessage = "Titlul poate avea cel mult 100 de caractere.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Descrierea este obligatorie.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Pretul este obligatoriu.")]
    [Range(0.01, 9999, ErrorMessage = "Pretul trebuie sa fie mai mare decat 0.")]
    public decimal? Price { get; set; }

    [Required(ErrorMessage = "Stocul este obligatoriu.")]
    [Range(1, 9999, ErrorMessage = "Stocul trebuie sa fie cel putin 1.")]
    public int? Stock { get; set; }

    [Required(ErrorMessage = "Alege starea produsului.")]
    public ProductCondition? Condition { get; set; }

    [Required(ErrorMessage = "Alege o categorie.")]
    public int? CategoryId { get; set; }

    [Required(ErrorMessage = "Imaginea este obligatorie.")]
    public IFormFile? Image { get; set; }

    // optiunile pentru dropdown categorii
    public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();
}