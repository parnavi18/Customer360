using System.ComponentModel.DataAnnotations;
using ComplaintServices.Enums;

namespace ComplaintServices.Entities;

public class SlaPolicy
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [MaxLength(80)]
    public string Category { get; set; } = "*";

    public ComplaintPriority Priority { get; set; }
    public int ResolutionHours { get; set; }
    public int EscalationHours { get; set; }
}
