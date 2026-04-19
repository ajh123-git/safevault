using SafeVault.Api.Models;

namespace SafeVault.Api.Services;

public interface IUserStore
{
    IReadOnlyCollection<User> GetAll();

    User? FindById(int id);

    User? FindByUsername(string username);
}