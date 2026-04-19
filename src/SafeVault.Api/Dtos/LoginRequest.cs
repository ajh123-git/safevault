using System.ComponentModel.DataAnnotations;

namespace SafeVault.Api.Dtos;

public sealed class LoginRequest
{
    private string _username = string.Empty;
    private string _password = string.Empty;

    [Required]
    [StringLength(32, MinimumLength = 3)]
    [RegularExpression(@"^[A-Za-z0-9_.-]+$", ErrorMessage = "Username can only contain letters, numbers, dots, underscores, and hyphens.")]
    public string Username
    {
        get => _username;
        set => _username = string.IsNullOrWhiteSpace(value) ? string.Empty : value.Trim();
    }

    [Required]
    [StringLength(128, MinimumLength = 6)]
    [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).+$", ErrorMessage = "Password must include at least one letter and one number.")]
    public string Password
    {
        get => _password;
        set => _password = value ?? string.Empty;
    }
}