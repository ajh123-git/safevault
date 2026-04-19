using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using SafeVault.Api.Dtos;
using Xunit;

namespace SafeVault.Tests;

public sealed class AuthAndAuthorizationTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public AuthAndAuthorizationTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task EmptyUsernameIsRejected()
    {
        using var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Username = string.Empty,
            Password = "User123!"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task WeakPasswordIsRejected()
    {
        using var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Username = "alice",
            Password = "123"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task SqlInjectionStyleInputIsRejected()
    {
        using var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Username = "admin' OR '1'='1",
            Password = "User123!"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task LoginSucceedsWithValidCredentials()
    {
        using var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Username = "alice",
            Password = "User123!"
        });

        response.EnsureSuccessStatusCode();

        var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponse>();

        Assert.NotNull(loginResponse);
        Assert.False(string.IsNullOrWhiteSpace(loginResponse!.Token));
        Assert.Equal("alice", loginResponse.User.Username);
        Assert.Equal("User", loginResponse.User.Role);
    }

    [Fact]
    public async Task AnonymousUserCannotViewAllUsers()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/users");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task NormalUserCannotViewAllUsers()
    {
        using var client = _factory.CreateClient();
        var token = await LoginAsync(client, "alice", "User123!");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.GetAsync("/api/users");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task AdminCanViewAllUsers()
    {
        using var client = _factory.CreateClient();
        var token = await LoginAsync(client, "admin", "Admin123!");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.GetAsync("/api/users");

        response.EnsureSuccessStatusCode();
        var users = await response.Content.ReadFromJsonAsync<List<UserDto>>();

        Assert.NotNull(users);
        Assert.True(users!.Count >= 2);
    }

    [Fact]
    public async Task NormalUserCanOnlyViewOwnRecord()
    {
        using var client = _factory.CreateClient();
        var token = await LoginAsync(client, "alice", "User123!");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var ownResponse = await client.GetAsync("/api/users/me");
        ownResponse.EnsureSuccessStatusCode();

        var ownUser = await ownResponse.Content.ReadFromJsonAsync<UserDto>();

        Assert.NotNull(ownUser);
        Assert.Equal("alice", ownUser!.Username);

        var otherResponse = await client.GetAsync("/api/users/1");

        Assert.Equal(HttpStatusCode.Forbidden, otherResponse.StatusCode);
    }

    private static async Task<string> LoginAsync(HttpClient client, string username, string password)
    {
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Username = username,
            Password = password
        });

        response.EnsureSuccessStatusCode();

        var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.NotNull(loginResponse);
        Assert.False(string.IsNullOrWhiteSpace(loginResponse!.Token));

        return loginResponse.Token;
    }
}