using System.ComponentModel.DataAnnotations;

namespace ServiceRequestServices.Dtos;

public class CreateRequestDto
{
    [Range(1, int.MaxValue)] public int CustomerId { get; set; }
    public int? AccountId { get; set; }
    [Required, AllowedValues("ChequeBook", "DebitCard", "AccountUpdate")]
    public string Type { get; set; } = "";
    [MaxLength(1000)] public string? Details { get; set; }
}

public class DecisionDto
{
    [MaxLength(500)] public string? Remarks { get; set; }
}

public class StatusDto
{
    [Required, AllowedValues("InProgress", "Completed")]
    public string Status { get; set; } = "";
}

public class CommunicationDto
{
    public Guid? EventId { get; set; }
    public int? RequestId { get; set; }
    public int? ComplaintId { get; set; }
    [Required, MaxLength(30)] public string Channel { get; set; } = "";
    [Required, MaxLength(200)] public string Subject { get; set; } = "";
    [Required, MaxLength(2000)] public string Message { get; set; } = "";
}