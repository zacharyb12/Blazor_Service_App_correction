namespace Blazor_Service_App.Models
{
    public class UpdateService
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public DateTime DateService { get; set; }
        public string? Informations { get; set; }
        public string? ImageUrl { get; set; }
        public bool Actif { get; set; }
    }
}
