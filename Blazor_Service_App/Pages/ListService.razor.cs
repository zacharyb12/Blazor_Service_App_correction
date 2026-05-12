using Blazor_Service_App.Models;
using Blazor_Service_App.Services;
using Microsoft.AspNetCore.Components;

namespace Blazor_Service_App.Pages
{
    public partial class ListService()
    {
        public List<ServiceItem> Collections { get; set; } = new();

        private bool IsAuth { get; set; } = false;

        [Inject]
        private IServiceItemService _service {  get; set; }

        [Inject]
        private IAuthService _authService { get; set; }

        [Inject]
        private NavigationManager _nav { get; set; }

        protected override async Task OnInitializedAsync()
        {
            Collections = _service.GetAll();
            IsAuth = await _authService.IsAuthenticated();
        }

        public void NavigateToDetails(int id)
        {
            _nav.NavigateTo($"/details/{id}");
        }
    }
}
