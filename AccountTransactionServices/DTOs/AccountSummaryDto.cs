namespace AccountTransactionServices.DTOs
{
    public class AccountSummaryDto
    {
        public int AccountId { get; set; }
        public int CustomerId { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
        public string AccountType { get; set; } = string.Empty;
        public decimal CurrentBalance { get; set; }
        public decimal TotalCredits { get; set; }
        public decimal TotalDebits { get; set; }
        public int TransactionCount { get; set; }
        public string Currency { get; set; } = "INR";
        public string Status { get; set; } = "Active";
    }
}
