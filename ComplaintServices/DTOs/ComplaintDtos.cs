using System.ComponentModel.DataAnnotations;
using ComplaintServices.Enums;

namespace ComplaintServices.DTOs;

public record CreateComplaintDto(
    [Required] Guid CustomerId,
    Guid? AccountId,
    [Required, MaxLength(80)] string Category,
    [Required, MaxLength(80)] string SubCategory,
    [Required, MaxLength(160)] string Subject,
    [Required, MaxLength(2000)] string Description,
    ComplaintPriority Priority = ComplaintPriority.Medium
);

public record AssignComplaintDto([Required, MaxLength(100)] string AssignedToUserId);
public record UpdatePriorityDto(ComplaintPriority Priority, string? Reason);
public record UpdateStatusDto(ComplaintStatus Status, string? Notes);
public record ResolveComplaintDto([Required, MaxLength(1500)] string ResolutionSummary);

public record ComplaintHistoryDto(
    Guid Id,
    string Action,
    string? OldValue,
    string? NewValue,
    string ChangedBy,
    string? Notes,
    DateTime ChangedAt
);

public record ComplaintSummaryDto(
    Guid Id,
    string TicketNumber,
    string Subject,
    ComplaintPriority Priority,
    ComplaintStatus Status,
    string? AssignedToUserId,
    DateTime DueAt,
    bool IsSlaBreached,
    bool IsSlaAtRisk
);

public record ComplaintDetailDto(
    Guid Id,
    string TicketNumber,
    Guid CustomerId,
    Guid? AccountId,
    string Category,
    string SubCategory,
    string Subject,
    string Description,
    ComplaintPriority Priority,
    ComplaintStatus Status,
    string? AssignedToUserId,
    DateTime DueAt,
    DateTime? ResolvedAt,
    string? ResolutionSummary,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    bool IsSlaBreached,
    IReadOnlyList<ComplaintHistoryDto> History
);

public record CustomerComplaint360Dto(
    Guid CustomerId,
    int OpenCount,
    int BreachedCount,
    IReadOnlyList<ComplaintSummaryDto> RecentComplaints
);

public record SlaSummaryDto(
    int Open,
    int InProgress,
    int Escalated,
    int Breached,
    int DueWithin4Hours
);
