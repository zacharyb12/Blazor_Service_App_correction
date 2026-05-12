using Blazor_Service_App.Models;
using System.Net.Http.Json;

namespace Blazor_Service_App.Services
{
    public class ServiceItemService(HttpClient _client) : IServiceItemService
    {
        public static List<ServiceItem> MyServices = new()
        {
            new ServiceItem()
            {
                Id = 1,
                Informations = "Aide Pour les impôts",
                AccompagnateurId = 1,
                Actif = true,
                Participants = new List<string>(),
                Type = "Secrétariat",
                ImageUrl = "https://cdn.pixabay.com/photo/2014/07/06/13/55/calculator-385506_1280.jpg",
                DateService = DateTime.Now
            },
             new ServiceItem()
            {
                Id = 2,
                Informations = "Aide pour les soins de santé",
                AccompagnateurId = 1,
                Actif = true,
                Participants = new List<string>(),
                Type = "Santé",
                ImageUrl = "https://cdn.pixabay.com/photo/2015/07/30/14/36/hypertension-867855_1280.jpg",
                DateService = DateTime.Now
            },
            new ServiceItem()
            {
                Id = 3,
                Informations = "Aide pour le gardiennage des enfants",
                AccompagnateurId = 1,
                Actif = true,
                Participants = new List<string>(),
                Type = "Garderie",
                ImageUrl = "https://cdn.pixabay.com/photo/2022/07/31/06/09/day-care-center-7355024_1280.jpg",
                DateService = DateTime.Now
            },
        };

        //public async Task<List<ServiceItem>> GetAll()
        //{
        //    return await _client.GetFromJsonAsync<List<ServiceItem>>("");
        //}

        public List<ServiceItem> GetAll()
        {
            return MyServices;
        }

        public ServiceItem? GetById(int id)
        {
            return MyServices.FirstOrDefault(s => s.Id == id);
        }

        public bool AddService(AddServiceItem newService)
        {
            ServiceItem serviceToAdd = new()
            {
                Id = MyServices.Last().Id + 1, 
                Type = newService.Type,
                ImageUrl = newService.ImageUrl,
                Informations = newService.Informations,
                DateService = newService.DateService,
                AccompagnateurId = 1,
                Actif = true,
                Participants = new List<string>()
            };

            int countBefore = MyServices.Count;

            MyServices.Add(serviceToAdd);

            int countAfter = MyServices.Count;

            return countAfter > countBefore;
        }

        public bool DeleteService(int id)
        {
            int index = MyServices.FindIndex(s => s.Id == id);

            if(index == -1)
            {
                return false;
            }

            int countBefore = MyServices.Count;

            MyServices.RemoveAt(index);

            int countAfter = MyServices.Count;

            return countAfter < countBefore;
        }

        public bool UpdateService(UpdateService updatedService)
        {
            int index = MyServices.FindIndex(s => s.Id == updatedService.Id);

            if (index == -1)
            {
                return false;
            }

            MyServices[index].Informations = updatedService.Informations;
            MyServices[index].Actif = updatedService.Actif;
            MyServices[index].DateService = updatedService.DateService;
            MyServices[index].Type = updatedService.Type;
            MyServices[index].ImageUrl = updatedService.ImageUrl;

            return true;
        }

        public bool UpdateStatusService(int id)
        {
            int index = MyServices.FindIndex(s => s.Id == id);

            if (index == -1)
            {
                return false;
            }

            MyServices[index].Actif = !MyServices[index].Actif;
            return true;
        }

        public bool AddPersonToParticipants(string name,int id)
        {
            int index = MyServices.FindIndex(s => s.Id == id);

            if (index == -1)
            {
                return false;
            }

            int countBefore = MyServices[index].Participants.Count;

            MyServices[index].Participants.Add(name);

            int countAfter = MyServices[index].Participants.Count;

            return countBefore < countAfter;
        }
    }
}
