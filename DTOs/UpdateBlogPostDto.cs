
using System.ComponentModel.DataAnnotations;

namespace WPFW3.DTOs;

public class UpdateBlogPostDto
{
    [Required(ErrorMessage = "Titel is verplicht.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Titel moet tussen 2 en 100 tekens bevatten.")]
    public string Titel { get; set; } = string.Empty;

    [Required(ErrorMessage = "Inhoud is verplicht.")]
    [StringLength(5000, MinimumLength = 10, ErrorMessage = "Inhoud moet tussen 10 en 5000 tekens bevatten.")]
    public string Inhoud { get; set; } = string.Empty;

    [Required(ErrorMessage = "Publicatiedatum is verplicht.")]
    public DateTime? Publicatiedatum { get; set; }
}
