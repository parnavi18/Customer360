using Microsoft.AspNetCore.Routing.Constraints;
using System.ComponentModel.DataAnnotations;

namespace ServiceRequestServices.Models
{
    //Id, CustomerId, AccountId, Type, Status, Details, CreatedAt
    public class ServiceRequest
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int AccountId { get; set; }
        public string Type { get; set; } = "";
        public string Status { get; set; } = "Pending";
        [MaxLength(1000)]
        public string? Details { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<RequestApproval> Approvals { get; set; } = new();
        public List<Communication> Communications { get; set; } = new();
    }
}
