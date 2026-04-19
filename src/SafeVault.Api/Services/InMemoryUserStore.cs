using SafeVault.Api.Models;

namespace SafeVault.Api.Services;

public sealed class InMemoryUserStore : IUserStore
{
    private readonly IReadOnlyDictionary<int, User> _usersById;
    private readonly IReadOnlyDictionary<string, User> _usersByUsername;

    public InMemoryUserStore(IPasswordService passwordService)
    {
        var users = new[]
        {
            new User
            {
                Id = 1,
                Username = InputSanitizer.NormalizeUsername("admin"),
                Password = passwordService.HashPassword("Admin123!"),
                Role = "Admin"
            },
            new User
            {
                Id = 2,
                Username = InputSanitizer.NormalizeUsername("alice"),
                Password = passwordService.HashPassword("User123!"),
                Role = "User"
            }
        };

        _usersById = users.ToDictionary(user => user.Id);
        _usersByUsername = users.ToDictionary(user => user.Username, StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyCollection<User> GetAll()
    {
        return _usersById.Values.Select(Clone).OrderBy(user => user.Id).ToList();
    }

    public User? FindById(int id)
    {
        return _usersById.TryGetValue(id, out var user) ? Clone(user) : null;
    }

    public User? FindByUsername(string username)
    {
        var normalizedUsername = InputSanitizer.NormalizeUsername(username);
        if (!InputSanitizer.IsSafeUsername(normalizedUsername))
        {
            return null;
        }

        return _usersByUsername.TryGetValue(normalizedUsername, out var user) ? Clone(user) : null;
    }

    private static User Clone(User user)
    {
        return new User
        {
            Id = user.Id,
            Username = user.Username,
            Password = user.Password,
            Role = user.Role
        };
    }
}