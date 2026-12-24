using System.ComponentModel.DataAnnotations;
using ComplaintServices.Enums;

namespace ComplaintServices.Entities;

public class Complaint
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [MaxLength(32)]
    public string TicketNumber { get; set; } = string.Empty;

    public Guid CustomerId { get; set; }
    public Guid? AccountId { get; set; }

    [MaxLength(80)]
    public string Category { get; set; } = string.Empty;

    [MaxLength(80)]
    public string SubCategory { get; set; } = string.Empty;

    [MaxLength(160)]
    public string Subject { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    public ComplaintPriority Priority { get; set; } = ComplaintPriority.Medium;
    public ComplaintStatus Status { get; set; } = ComplaintStatus.Open;

    [MaxLength(100)]
    public string? AssignedToUserId { get; set; }

    public DateTime DueAt { get; set; }
    public DateTime? ResolvedAt { get; set; }

    [MaxLength(1500)]
    public string? ResolutionSummary { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [Timestamp]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public ICollection<ComplaintHistory> History { get; set; } = new List<ComplaintHistory>();
}
