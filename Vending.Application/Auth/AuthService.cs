using Vending.Domain.Entities;

namespace Vending.Application.Auth;

public class AuthService : IAuthService
{
    private readonly List<User> _users =
    [
        new User
        {
            UserId = Guid.NewGuid(),
            Email = "admin@test.com",
            FullName = "Admin User",
            IsActive = true
        }
    ];

    public Task<User?> LoginAsync(string email, string password)
    {
        var user = _users.FirstOrDefault(x => x.Email == email);

        return Task.FromResult(user);
    }
}