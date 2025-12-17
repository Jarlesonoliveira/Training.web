using Training.Web.Api.Models;

namespace Training.Web.Api.Services
{
    public interface IPartnerService
    {
        List<PartnerLogoModel> GetPartnerLogos(bool? status = null, string? orderBy = null, string? direction = null);
    }

    public class PartnerService : IPartnerService
    {

        public PartnerService()
        {

        }

        public List<PartnerLogoModel> GetPartnerLogos(bool? status = null, string? orderBy = null, string? direction = null)
        {
            var mockLogos = new List<PartnerLogoModel>
            {
              new PartnerLogoModel
              {
                  Id = 1,
                  Name = "Título",
                  LogoUrl = "https://via.placeholder.com/150?text=Titulo",
                  Status = true,
                  Description = "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor Lorem Ipsum dolor sit"
              },
              new PartnerLogoModel
              {
                  Id = 2,
                  Name = "Iniciativas IA",
                  LogoUrl = "https://via.placeholder.com/150?text=Iniciativas+IA",
                  Status = true,
                  Description = "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor Lorem Ipsum dolor sit"
              },
              new PartnerLogoModel
              {
                  Id = 3,
                  Name = "Os Agilistas",
                  LogoUrl = "https://via.placeholder.com/150?text=Os+Agilistas",
                  Status = true,
                  Description = "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor Lorem Ipsum dolor sit"
              },
              new PartnerLogoModel
              {
                  Id = 4,
                  Name = "Round",
                  LogoUrl = "https://via.placeholder.com/150?text=Round",
                  Status = true,
                  Description = "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor Lorem Ipsum dolor sit"
              },
              new PartnerLogoModel
              {
                  Id = 5,
                  Name = "Dti",
                  LogoUrl = "https://via.placeholder.com/150?text=Dti",
                  Status = true,
                  Description = "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor Lorem Ipsum dolor sit"
              },
              new PartnerLogoModel
              {
                  Id = 6,
                  Name = "Item a definir",
                  LogoUrl = "https://via.placeholder.com/150?text=Item+Definir",
                  Status = true,
                  Description = "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor Lorem Ipsum dolor sit"
              }
            };

            var query = mockLogos.AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(l => l.Status == status.Value);
            }

            if (!string.IsNullOrEmpty(orderBy))
            {
                bool ascending = string.Equals(direction, "asc", StringComparison.OrdinalIgnoreCase);

                query = orderBy.ToLower() switch
                {
                    "name" => ascending ? query.OrderBy(l => l.Name) : query.OrderByDescending(l => l.Name),
                    "status" => ascending ? query.OrderBy(l => l.Status) : query.OrderByDescending(l => l.Status),
                    _ => query
                };
            }

            return query.ToList();
        }
    }
}
