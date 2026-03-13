using LicenseService.API.CORS.Queries;
using LicenseService.API.Model;
using Microsoft.EntityFrameworkCore;

namespace LicenseService.API.CORS.Handlers
{
    public class GetLicensesHandler
    {
        private readonly ApplicationDbContext _context;

        public GetLicensesHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<License>> Handle(GetLicensesQuery query)
        {
            return await _context.Licenses
                .Where(x => x.TenantId == query.TenantId)
                .ToListAsync();
        }
    }
}
