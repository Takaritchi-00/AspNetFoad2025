using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace WebAPIFoad2025.Entities
{
    public class UsersColis
    {
        [Key]
        public int IdUserColis { get; set; }

        [MaxLength(80), Required(ErrorMessage = "*")]
        public string Nom { get; set; }
        [MaxLength(80), Required(ErrorMessage = "*")]
        public string Prenom { get; set; }

        [MaxLength(80), Required(ErrorMessage = "*")]
        public string Email { get; set; }

        [MaxLength(150), Required(ErrorMessage = "*")]
        public string Adresse { get; set; }

        [MaxLength(10), Required(ErrorMessage = "*")]
        public string Statut { get; set; }

        [MaxLength(20), Required(ErrorMessage = "*")]
        public string Cni { get; set; }

        [MaxLength(15), Required(ErrorMessage = "*")]
        public string Telephone { get; set; }
    }
}
