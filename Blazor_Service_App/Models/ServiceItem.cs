namespace Blazor_Service_App.Models
{
    public class ServiceItem
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public DateTime DateService { get; set; }
        public string? Informations { get; set; }
        public string? ImageUrl { get; set; }
        public bool Actif { get; set; }
        public int AccompagnateurId { get; set; }
        public List<string> Participants { get; set; } = new();
    }
}
