using System.Text.Json.Serialization;

namespace SafeVault.Api.Models;

public sealed class User
{
    public int Id { get; set; }

    public string Username { get; set; } = string.Empty;

    [JsonIgnore]
    public string Password { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;
}