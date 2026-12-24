using Shared;
using System.Net;
using System.Net.Http.Headers;

namespace ServiceRequestServices.Clients;

// Adds a short-lived service token to every outgoing call.
public class ServiceAuthHandler(IConfiguration config) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken ct)
    {
        request.Headers.Authorization = new AuthenticationHeaderValue(
            "Bearer", ServiceToken.Create(config, "ServiceCommunication.Api"));
        return base.SendAsync(request, ct);
    }
}

// Endpoint paths and response fields are assumptions: confirm them with your team.
public class CustomerClient(HttpClient http)
{
    public async Task<bool> Exists(int customerId)
    {
        using var res = await http.GetAsync($"api/customers/{customerId}");
        if (res.StatusCode == HttpStatusCode.NotFound) return false;
        res.EnsureSuccessStatusCode();
        return true;
    }
}

public class AccountClient(HttpClient http)
{
    private record Account(int CustomerId);

    public async Task<bool> BelongsTo(int accountId, int customerId)
    {
        using var res = await http.GetAsync($"api/accounts/{accountId}");
        if (res.StatusCode == HttpStatusCode.NotFound) return false;
        res.EnsureSuccessStatusCode();
        var account = await res.Content.ReadFromJsonAsync<Account>();
        return account?.CustomerId == customerId;
    }
}

public class ComplaintClient(HttpClient http)
{
    private record Complaint(int CustomerId);

    public async Task<bool> BelongsTo(int complaintId, int customerId)
    {
        using var res = await http.GetAsync($"api/complaints/{complaintId}");
        if (res.StatusCode == HttpStatusCode.NotFound) return false;
        res.EnsureSuccessStatusCode();
        var complaint = await res.Content.ReadFromJsonAsync<Complaint>();
        return complaint?.CustomerId == customerId;
    }
}