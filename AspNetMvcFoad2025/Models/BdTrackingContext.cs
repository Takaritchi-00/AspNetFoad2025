using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace AspNetMvcFoad2025.Models
{
	public class BdTrackingContext: DbContext 
	{
        public BdTrackingContext() : base("connBdTracking")
        {

        }
       public DbSet<Colis> colis { get; set; }
       public DbSet<Client> clients { get; set; }
       public DbSet<Admin> admins { get; set; }
       public DbSet<DemandeColis> demandeColis { get; set; }
       public DbSet<SuiviDemande> suiviDemandes { get; set; }
       public DbSet<Livreur> livreurs { get; set; }
       public DbSet<UsersColis> userColis { get; set; }
       public DbSet<Lieu> lieu { get; set; }

    }
}