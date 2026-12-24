using System.ComponentModel.DataAnnotations;

namespace ServiceRequestServices.Models
{
    public class Communication
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int? RequestId { get; set; }
        public int? ComplaintId { get; set; }    // from Complaint service
        public Guid? EventId { get; set; }       // blocks duplicates

        [MaxLength(30)]
        public string Channel { get; set; } = "";

        [MaxLength(200)]
        public string Subject { get; set; } = "";

        [MaxLength(2000)]
        public string Message { get; set; } = "";
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
        public ServiceRequest? Request { get; set; }
    }
}
