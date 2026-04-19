using SafeVault.Api.Models;

namespace SafeVault.Api.Services;

public interface IJwtTokenService
{
    string CreateToken(User user);
}