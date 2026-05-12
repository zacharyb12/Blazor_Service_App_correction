using System.ComponentModel.DataAnnotations;

namespace Blazor_Service_App.Models
{
    public class AddServiceItem
    {
        [Required(ErrorMessage ="Le champ type est obligatoire")]
        [MaxLength(50,ErrorMessage = "Le champ type ne peut faire plus de 50 caractères")]
        public string Type { get; set; }

        [Required(ErrorMessage = "Le champ Date est obligatoire")]
        public DateTime DateService { get; set; } = DateTime.Now;
        public string? Informations { get; set; }
        public string? ImageUrl { get; set; }
    }
}
