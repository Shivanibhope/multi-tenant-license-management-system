namespace LicenseService.API.CORS.Commands
{
    public class ApplyLicenseCommand
    {
        public string ApplicantName { get; set; }
        public string LicenseType { get; set; }
        public Guid TenantId { get; set; }
    }
}
