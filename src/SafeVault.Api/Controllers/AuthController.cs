using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafeVault.Api.Dtos;
using SafeVault.Api.Services;

namespace SafeVault.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IJwtTokenService _tokenService;
    private readonly IPasswordService _passwordService;
    private readonly IUserStore _userStore;

    public AuthController(IUserStore userStore, IPasswordService passwordService, IJwtTokenService tokenService)
    {
        _userStore = userStore;
        _passwordService = passwordService;
        _tokenService = tokenService;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public ActionResult<LoginResponse> Login([FromBody] LoginRequest request)
    {
        var username = InputSanitizer.NormalizeUsername(request.Username);
        var user = _userStore.FindByUsername(username);
        if (user is null || !_passwordService.VerifyPassword(user.Password, request.Password))
        {
            return Unauthorized(new { message = "Invalid username or password." });
        }

        var response = new LoginResponse
        {
            Token = _tokenService.CreateToken(user),
            User = new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Role = user.Role
            }
        };

        return Ok(response);
    }
}