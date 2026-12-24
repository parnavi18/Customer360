using System.ComponentModel.DataAnnotations;

namespace ServiceRequestServices.Models
{
    //Id, RequestId, ApproverId, Decision, Remarks, DecidedAt
    public class RequestApproval
    {
        public int Id { get; set; }
        public int RequestId { get; set; }
        public int ApproverId { get; set; }
        public string Decision { get; set; } = "";

        [MaxLength(500)]
        public string? Remarks { get; set; }
        public DateTime DecidedAt { get; set; } = DateTime.UtcNow;

        public ServiceRequest? Request { get; set; }

    }
}
