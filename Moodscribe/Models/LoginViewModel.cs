// Models/LoginViewModel.cs
using System.ComponentModel.DataAnnotations;

namespace Moodscribe.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Email or username is required")]
    public string EmailOrUsername { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
    public string Password { get; set; } = string.Empty;
}