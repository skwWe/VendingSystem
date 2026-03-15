using Vending.Domain.Entities;

namespace Vending.Application.Auth;

public interface IAuthService
{
    Task<User?> LoginAsync(string email, string password);
}