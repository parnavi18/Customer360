using System.ComponentModel.DataAnnotations;

namespace AccountTransactionServices.Models
{
    public class Transaction
    {
        public int Id { get; set; }

        public int AccountId { get; set; }

        [Required]
        [MaxLength(40)]
        public string TransactionReference { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string TransactionType { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "79228162514264337593543950335")]
        public decimal Amount { get; set; }

        public decimal BalanceAfter { get; set; }

        public DateTime TransactionDate { get; set; }

        [MaxLength(250)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Completed";

        public Account? Account { get; set; }
    }
}
