using Blazor_Service_App.Models;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components;

namespace Blazor_Service_App.Services
{
    public class AuthService(ILocalStorageService _service,NavigationManager _nav) : IAuthService
    {

        public static List<User> Users = new()
        {
            new User()
            {
                Id = 1,
                Email = "admin@mail.com",
                Password = "Admin1234",
                Username = "Admin",
                Role = "Admin",
                CreatedAt = DateTime.Now.AddYears(-4),
            },
            new User()
            {
                Id = 2,
                Email = "user@mail.com",
                Password = "User1234",
                Username = "User",
                Role = "User",
                CreatedAt = DateTime.Now.AddYears(-3),
            },
        };

        public User? CurrentUser { get; private set; }


        public event Action? OnChange;


        // renvoie un bool qui informe sur l'état d'authentification de l'utilisateur
        public async Task<bool> IsAuthenticated()
        {
            CurrentUser = await _service.GetItemAsync<User>("User");

            return CurrentUser != null;
        }


        // Permet d'enregistrer les informations utilisateurs
        private async Task SetUser(User user)
        {
            await _service.SetItemAsStringAsync("Role",user.Role);
            await _service.SetItemAsStringAsync("Username",user.Username);
            await _service.SetItemAsync("User",user);

            CurrentUser = user;
            NotifyStateChanged();
        }


        // Déclenche le délégué pour notifier l'application d'un changement d'état
        private void NotifyStateChanged()
        {
            OnChange?.Invoke();
        }


        public async Task<bool> Register(RegisterForm form)
        {
            int index = Users.FindIndex(u => u.Email == form.Email);

            if(index != -1)
            {
                return false;
            }

            User u = new()
            {
                Id = Users.Last().Id + 1,
                Email = form.Email,
                Password = form.Password,
                Username = form.Username,
                Role = "User",
                CreatedAt = DateTime.Now,
            };

            Users.Add(u);

            await SetUser(u);

            return true;
        }

        public async Task<bool> Login(LoginForm form)
        {
            User? u = Users.FirstOrDefault(u => u.Email == form.Email && u.Password == form.Password);

            if(u == null)
            {
                return false;
            }

            await SetUser(u);
            return true;
        }


        public async Task<bool> Logout()
        {
            await _service.ClearAsync();
            CurrentUser = null;

            NotifyStateChanged();
            _nav.NavigateTo("/");

            return CurrentUser == null;
        }

    }
}
