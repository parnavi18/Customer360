using ComplaintServices.Data;
using ComplaintServices.Enums;
using Microsoft.EntityFrameworkCore;

namespace ComplaintServices.Services;

public class SlaCalculatorService
{
    private readonly ComplaintDbContext _db;

    public SlaCalculatorService(ComplaintDbContext db)
    {
        _db = db;
    }

    public async Task<(int ResolutionHours, int EscalationHours, DateTime DueAt)> CalculateDueDateAsync(
        string category,
        ComplaintPriority priority,
        DateTime createdAtUtc,
        CancellationToken ct = default)
    {
        var policy = await _db.SlaPolicies.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Category == category && p.Priority == priority, ct)
            ?? await _db.SlaPolicies.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Category == "*" && p.Priority == priority, ct);

        var resolutionHours = policy?.ResolutionHours ?? 72;
        var escalationHours = policy?.EscalationHours ?? 48;

        return (resolutionHours, escalationHours, createdAtUtc.AddHours(resolutionHours));
    }

    public bool IsBreached(DateTime dueAtUtc, DateTime? resolvedAtUtc, DateTime? nowUtc = null)
    {
        var now = nowUtc ?? DateTime.UtcNow;
        return resolvedAtUtc is null && now > dueAtUtc;
    }

    public bool IsAtRisk(DateTime dueAtUtc, DateTime? resolvedAtUtc, int warningHours = 4, DateTime? nowUtc = null)
    {
        var now = nowUtc ?? DateTime.UtcNow;
        return resolvedAtUtc is null && now <= dueAtUtc && dueAtUtc <= now.AddHours(warningHours);
    }
}
