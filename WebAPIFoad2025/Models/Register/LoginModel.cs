using System.ComponentModel.DataAnnotations;

namespace WebAPIFoad2025.Models.Register
{
    public class LoginModel
    {
        [Required(ErrorMessage = "Le nom est obligatoire")]
        public string? Username { get; set; }
        [Required(ErrorMessage = "Le mot de passe est obligatoire")]
        public string? Password { get; set; }
    }
}
