using Training.Web.Api.Data;
using Training.Web.Api.Models;

namespace Training.Web.Api.Services
{
    public interface ILeadService
    {
        LeadModel AddLead(LeadModel leadModel);
    }

    public class LeadService : ILeadService
    {
        private readonly ApplicationDbContext _context;

        public LeadService(ApplicationDbContext context)
        {
            _context = context;
        }

        public LeadModel AddLead(LeadModel leadModel)
        {
            _context.Leads.Add(leadModel);
            _context.SaveChanges();
            return leadModel;
        }
    }
}
