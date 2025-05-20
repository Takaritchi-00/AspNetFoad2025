using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AspNetMvcFoad2025.Models
{
    public class DemandeColis
    {
        [Key]
        public int IdDemandeColis { get; set; }

        [Display(Name = "Client")]
        public int? IdClient { get; set; }
        [ForeignKey("IdClient")] 
        public virtual Client Client { get; set; }


        [Display(Name = "Colis")]
        public int? IdColis { get; set; }
        [ForeignKey("IdColis")] 
        public virtual Colis Colis { get; set; }


        [Display(Name = "livreur")]
        public int? IdLivreur { get; set; }
        [ForeignKey("IdLivreur")] 
        public virtual Livreur Livreur { get; set; }


        [DataType(DataType.Date), Display(Name = "Date Livrer"), Required(ErrorMessage = "*")]
        public DateTime? DateLivrer { get; set; }


        [DataType(DataType.Date), Display(Name = "Date Souhaiter"), Required(ErrorMessage = "*")]
        public DateTime? DateSouhaite { get; set; }


        [DataType(DataType.Date), Display(Name = "Date Demande"), Required(ErrorMessage = "*")]
        public DateTime? DateDemande { get; set; }


        [MaxLength(10), Display(Name = "Statut"), Required(ErrorMessage = "*")]
        public string StatutDemande { get; set; }


        [MaxLength(25), Display(Name = "Lieu Depart"), Required(ErrorMessage = "*")]
        public string lieuDepart { get; set; }


        [MaxLength(25), Display(Name = "Lieu Arrive"), Required(ErrorMessage = "*")]
        public string LieuArrive { get; set; }


        [Display(Name = "Prix"), Required(ErrorMessage = "*")]
        public float Prix { get; set; }


        [Display(Name = "lieu")]
        public int? IdLieu { get; set; }
        [ForeignKey(" IdLieu ")] public virtual Lieu Lieu { get; set; }
    }
}