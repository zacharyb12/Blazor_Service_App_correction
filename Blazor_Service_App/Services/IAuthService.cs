using Blazor_Service_App.Models;

namespace Blazor_Service_App.Services
{
    public interface IAuthService
    {
        event Action? OnChange;

        User? CurrentUser { get; }

        Task<bool> IsAuthenticated();
        Task<bool> Login(LoginForm form);
        Task<bool> Register(RegisterForm form);
        Task<bool> Logout();
    }
}
