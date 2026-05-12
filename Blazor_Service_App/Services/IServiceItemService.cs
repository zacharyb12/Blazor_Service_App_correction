using Blazor_Service_App.Models;

namespace Blazor_Service_App.Services
{
    public interface IServiceItemService
    {
        List<ServiceItem> GetAll();


        public ServiceItem? GetById(int id);

        bool AddService(AddServiceItem newService);


        bool DeleteService(int id);


        bool UpdateService(UpdateService updatedService);


        bool UpdateStatusService(int id);


        bool AddPersonToParticipants(string name, int id);

    }
}
