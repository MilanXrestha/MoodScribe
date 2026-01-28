// Models/PinLoginViewModel.cs
using System.ComponentModel.DataAnnotations;

namespace Moodscribe.Models;

public class PinLoginViewModel
{
    [Required(ErrorMessage = "Email or username is required")]
    public string EmailOrUsername { get; set; } = string.Empty;

    [Required(ErrorMessage = "PIN is required")]
    [StringLength(6, MinimumLength = 4, ErrorMessage = "PIN must be 4-6 digits")]
    [RegularExpression(@"^\d{4,6}$", ErrorMessage = "PIN must contain only digits")]
    public string Pin { get; set; } = string.Empty;
}