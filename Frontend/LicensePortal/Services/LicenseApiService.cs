using LicenseService.API.Model;

public class LicenseApiService
{
    private readonly HttpClient _httpClient;

    public LicenseApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<License>> GetLicenses()
    {
        return await _httpClient.GetFromJsonAsync<List<License>>("https://localhost:5001/api/license");
    }
}