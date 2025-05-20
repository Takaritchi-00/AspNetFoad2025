using Microsoft.EntityFrameworkCore;
using WebAPIFoad2025.Entities;

namespace WebAPIFoad2025.Helpers
{
    public class BdTracking01Context:DbContext
    {
        protected readonly IConfiguration Configuration;
        public BdTracking01Context(IConfiguration configuration)
        {
            Configuration = configuration;
        }
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseNpgsql(Configuration.GetConnectionString("connBdTracking"));
        }
        public DbSet<UsersColis> UsersColis { get; set; }
    }
}
