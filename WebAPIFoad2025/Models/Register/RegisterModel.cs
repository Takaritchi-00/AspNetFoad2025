using System.ComponentModel.DataAnnotations;
namespace WebAPIFoad2025.Models.Register
{
    public class RegisterModel
    {
        [Required(ErrorMessage = "Le nom est obligatoire")]
        public string? Username { get; set; }
        [EmailAddress]
        [Required(ErrorMessage = "L'email est obligatoire")]
        public string? Email { get; set; }
        [Required(ErrorMessage = "Le mot de passe est obligatoire")]
        public string? Password { get; set; }
    }
}
