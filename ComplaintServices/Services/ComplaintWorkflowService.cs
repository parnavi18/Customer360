using ComplaintServices.Enums;

namespace ComplaintServices.Services;

public class ComplaintWorkflowService
{
    private static readonly Dictionary<ComplaintStatus, ComplaintStatus[]> AllowedTransitions = new()
    {
        [ComplaintStatus.Open] = [ComplaintStatus.InProgress, ComplaintStatus.Escalated],
        [ComplaintStatus.InProgress] = [ComplaintStatus.Escalated, ComplaintStatus.Resolved],
        [ComplaintStatus.Escalated] = [ComplaintStatus.InProgress, ComplaintStatus.Resolved],
        [ComplaintStatus.Resolved] = [ComplaintStatus.Closed, ComplaintStatus.Reopened],
        [ComplaintStatus.Closed] = [ComplaintStatus.Reopened],
        [ComplaintStatus.Reopened] = [ComplaintStatus.InProgress, ComplaintStatus.Escalated, ComplaintStatus.Resolved]
    };

    public bool CanTransition(ComplaintStatus current, ComplaintStatus next) =>
        AllowedTransitions.TryGetValue(current, out var allowed) && allowed.Contains(next);

    public bool IsTerminalOrResolved(ComplaintStatus status) =>
        status is ComplaintStatus.Resolved or ComplaintStatus.Closed;
}
