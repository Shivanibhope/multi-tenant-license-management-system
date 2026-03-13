namespace LicenseService.API.Services
{
    public class LicenseRenewalJob
    {
        private readonly ApplicationDbContext _context;

        public LicenseRenewalJob(ApplicationDbContext context)
        {
            _context = context;
        }

        public void CheckLicenseRenewal()
        {
            var expiringLicenses = _context.Licenses
                .Where(l => l.CreatedDate < DateTime.Now.AddMonths(-11))
                .ToList();

            foreach (var license in expiringLicenses)
            {
                Console.WriteLine($"License {license.Id} needs renewal");
            }
        }
    }
}
