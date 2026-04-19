using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafeVault.Api.Dtos;
using SafeVault.Api.Models;
using SafeVault.Api.Services;

namespace SafeVault.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public sealed class UsersController : ControllerBase
{
    private readonly IUserStore _userStore;

    public UsersController(IUserStore userStore)
    {
        _userStore = userStore;
    }

    [HttpGet]
    [Authorize(Policy = "AdminsOnly")]
    public ActionResult<IEnumerable<UserDto>> GetAllUsers()
    {
        var users = _userStore.GetAll().Select(ToDto).ToList();
        return Ok(users);
    }

    [HttpGet("me")]
    public ActionResult<UserDto> GetCurrentUser()
    {
        var currentUser = GetCurrentUserRecord();
        return currentUser is null ? Unauthorized() : Ok(ToDto(currentUser));
    }

    [HttpGet("{id:int}")]
    public ActionResult<UserDto> GetUserById(int id)
    {
        var currentUser = GetCurrentUserRecord();
        if (currentUser is null)
        {
            return Unauthorized();
        }

        if (!User.IsInRole("Admin") && currentUser.Id != id)
        {
            return Forbid();
        }

        var user = _userStore.FindById(id);
        return user is null ? NotFound() : Ok(ToDto(user));
    }

    private User? GetCurrentUserRecord()
    {
        var idValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(idValue, out var id) ? _userStore.FindById(id) : null;
    }

    private static UserDto ToDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Role = user.Role
        };
    }
}