using LicenseService.API.CORS.Commands;
using LicenseService.API.Model;

namespace LicenseService.API.CORS.Handlers
{
    public class ApplyLicenseHandler
    {
        private readonly ApplicationDbContext _context;

        public ApplyLicenseHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<License> Handle(ApplyLicenseCommand command)
        {
            var license = new License
            {
                ApplicantName = command.ApplicantName,
                LicenseType = command.LicenseType,
                Status = "Pending",
                TenantId = command.TenantId,
                CreatedDate = DateTime.Now
            };

            _context.Licenses.Add(license);
            await _context.SaveChangesAsync();

            return license;
        }
    }
}
