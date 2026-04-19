using System.Text.RegularExpressions;

namespace SafeVault.Api.Services;

public static class InputSanitizer
{
    private static readonly Regex SafeUsernamePattern = new("^[A-Za-z0-9_.-]{3,32}$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public static string NormalizeUsername(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        return value.Trim();
    }

    public static bool IsSafeUsername(string? value)
    {
        var normalized = NormalizeUsername(value);
        return SafeUsernamePattern.IsMatch(normalized);
    }
}