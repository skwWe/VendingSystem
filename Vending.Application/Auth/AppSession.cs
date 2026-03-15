using Vending.Domain.Entities;

namespace Vending.Application.Auth;

public class AppSession
{
    public User? CurrentUser { get; set; }
}