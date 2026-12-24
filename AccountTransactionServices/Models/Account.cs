using System.ComponentModel.DataAnnotations;

namespace AccountTransactionServices.Models
{
    public class Account
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        [Required]
        [MaxLength(30)]
        public string AccountNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string AccountType { get; set; } = string.Empty;

        [Range(typeof(decimal), "0", "79228162514264337593543950335")]
        public decimal Balance { get; set; }

        [Required]
        [MaxLength(3)]
        public string Currency { get; set; } = "INR";

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Active";

        public DateTime OpenedAt { get; set; }

        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
