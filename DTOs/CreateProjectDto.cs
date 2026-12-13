
using System.ComponentModel.DataAnnotations;

namespace WPFW3.DTOs;

public class CreateProjectDto
{
    [Required(ErrorMessage = "Titel is verplicht.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Titel moet tussen 2 en 100 tekens bevatten.")]
    public string Titel { get; set; } = string.Empty;

    [Required(ErrorMessage = "Beschrijving is verplicht.")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "Beschrijving moet tussen 10 en 1000 tekens bevatten.")]
    public string Beschrijving { get; set; } = string.Empty;

    [Required(ErrorMessage = "Categorie is verplicht.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Categorie moet tussen 2 en 50 tekens bevatten.")]
    public string Categorie { get; set; } = string.Empty;

    [Url(ErrorMessage = "Vul een geldige GitHub-URL in.")]
    public string? GitHubUrl { get; set; }

    [Required(ErrorMessage = "Datum is verplicht.")]
    public DateTime? Datum { get; set; }
}
