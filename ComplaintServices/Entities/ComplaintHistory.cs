using System.ComponentModel.DataAnnotations;

namespace ComplaintServices.Entities;

public class ComplaintHistory
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ComplaintId { get; set; }
    public Complaint? Complaint { get; set; }

    [MaxLength(60)]
    public string Action { get; set; } = string.Empty;

    [MaxLength(120)]
    public string? OldValue { get; set; }

    [MaxLength(120)]
    public string? NewValue { get; set; }

    [MaxLength(100)]
    public string ChangedBy { get; set; } = "system";

    [MaxLength(1000)]
    public string? Notes { get; set; }

    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}
