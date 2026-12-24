using System.Net;

namespace ComplaintServices.Integrations;

public class CustomerValidationClient
{
    private readonly HttpClient _http;
    private readonly ILogger<CustomerValidationClient> _logger;

    public CustomerValidationClient(HttpClient http, ILogger<CustomerValidationClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<bool> ExistsAsync(Guid customerId, CancellationToken ct = default)
    {
        try
        {
            var response = await _http.GetAsync($"/api/customers/{customerId}/exists", ct);
            if (response.StatusCode == HttpStatusCode.NotFound) return false;
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Customer validation fallback triggered for {CustomerId}", customerId);
            return true;
        }
    }
}
