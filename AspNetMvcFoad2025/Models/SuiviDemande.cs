using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AspNetMvcFoad2025.Models
{
    public class SuiviDemande
    {
        [Key]
        public int IdSuivi { get; set; }


        [Display(Name = "Demande Colis")]
        public int? IdDemandeColis { get; set; }
        [ForeignKey("IdDemandeColis")] 
        public virtual DemandeColis DemandeColis { get; set; }


        [Display(Name = "Latitude"), Required(ErrorMessage = "*")]
        public float Latitude { get; set; }


        [Display(Name = "Longitude "), Required(ErrorMessage = "*")]
        public float Longitude { get; set; }
    }
}