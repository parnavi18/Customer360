using System.Net.Http.Json;

namespace ComplaintServices.Integrations;

public sealed record ComplaintCommunicationEvent(
    Guid CustomerId,
    Guid ComplaintId,
    string TicketNumber,
    string EventType,
    string Channel,
    string Message,
    DateTime OccurredAtUtc
);

public class CommunicationLogClient
{
    private readonly HttpClient _http;
    private readonly ILogger<CommunicationLogClient> _logger;

    public CommunicationLogClient(HttpClient http, ILogger<CommunicationLogClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task TryPublishAsync(ComplaintCommunicationEvent payload, CancellationToken ct = default)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("/api/communications/events", payload, ct);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "Communication service returned {StatusCode} for ticket {TicketNumber}",
                    response.StatusCode,
                    payload.TicketNumber);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to publish communication event for {TicketNumber}", payload.TicketNumber);
        }
    }
}
