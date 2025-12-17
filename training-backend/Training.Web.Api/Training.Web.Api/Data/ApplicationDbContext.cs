using Microsoft.EntityFrameworkCore;
using Training.Web.Api.Models;

namespace Training.Web.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        // Tabelas
        public DbSet<PartnerLogoModel> PartnerLogos { get; set; }
        public DbSet<PrivacyConsentModel> PrivacyConsents { get; set; }
        public DbSet<LeadModel> Leads { get; set; }
    }
}
