namespace LicenseService.API.Model
{
    public class License
    {
        public int Id { get; set; }
        public string ApplicantName { get; set; }
        public string LicenseType { get; set; }
        public string Status { get; set; }
        public Guid TenantId { get; set; }
        public DateTime CreatedDate { get; set; }
    }

}
