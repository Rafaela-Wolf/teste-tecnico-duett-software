using System.ComponentModel.DataAnnotations;

namespace DuettUsers.Api.Dtos;

public class ChangePasswordRequest
{
    [Required]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string NewPassword { get; set; } = string.Empty;

    [Required, Compare(nameof(NewPassword), ErrorMessage = "A confirmação da senha não confere.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
