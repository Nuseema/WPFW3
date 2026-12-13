
using System.ComponentModel.DataAnnotations;

namespace WPFW3.DTOs;

public class LoginDto
{
    [Required(ErrorMessage = "E-mailadres is verplicht.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Wachtwoord is verplicht.")]
    public string Password { get; set; } = string.Empty;
}
