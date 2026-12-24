using AccountTransactionServices.Models;
using Microsoft.EntityFrameworkCore;

namespace AccountTransactionServices.Data
{
    public class BankingDbContext : DbContext
    {
        public BankingDbContext(DbContextOptions<BankingDbContext> options)
            : base(options)
        {
        }

        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<Transaction> Transactions => Set<Transaction>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Account>(entity =>
            {
                entity.ToTable("Accounts");
                entity.HasKey(account => account.Id);
                entity.HasIndex(account => account.AccountNumber).IsUnique();
                entity.Property(account => account.Balance).HasPrecision(18, 2);
                entity.HasMany(account => account.Transactions)
                    .WithOne(transaction => transaction.Account)
                    .HasForeignKey(transaction => transaction.AccountId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasData(
                    new Account
                    {
                        Id = 1,
                        CustomerId = 101,
                        AccountNumber = "HCL0012345678",
                        AccountType = "Savings",
                        Balance = 125000m,
                        Currency = "INR",
                        Status = "Active",
                        OpenedAt = new DateTime(2024, 1, 15, 0, 0, 0, DateTimeKind.Utc)
                    },
                    new Account
                    {
                        Id = 2,
                        CustomerId = 101,
                        AccountNumber = "HCL0098765432",
                        AccountType = "Current",
                        Balance = 450000m,
                        Currency = "INR",
                        Status = "Active",
                        OpenedAt = new DateTime(2023, 8, 10, 0, 0, 0, DateTimeKind.Utc)
                    });
            });

            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.ToTable("Transactions");
                entity.HasKey(transaction => transaction.Id);
                entity.HasIndex(transaction => transaction.TransactionReference).IsUnique();
                entity.Property(transaction => transaction.Amount).HasPrecision(18, 2);
                entity.Property(transaction => transaction.BalanceAfter).HasPrecision(18, 2);

                entity.HasData(
                    new Transaction
                    {
                        Id = 1,
                        AccountId = 1,
                        TransactionReference = "TXN-2024-0001",
                        TransactionType = "Credit",
                        Amount = 50000m,
                        BalanceAfter = 125000m,
                        TransactionDate = new DateTime(2024, 6, 10, 10, 30, 0, DateTimeKind.Utc),
                        Description = "Salary credit",
                        Status = "Completed"
                    },
                    new Transaction
                    {
                        Id = 2,
                        AccountId = 1,
                        TransactionReference = "TXN-2024-0002",
                        TransactionType = "Debit",
                        Amount = 15000m,
                        BalanceAfter = 110000m,
                        TransactionDate = new DateTime(2024, 6, 12, 14, 15, 0, DateTimeKind.Utc),
                        Description = "ATM withdrawal",
                        Status = "Completed"
                    },
                    new Transaction
                    {
                        Id = 3,
                        AccountId = 2,
                        TransactionReference = "TXN-2024-0003",
                        TransactionType = "Credit",
                        Amount = 450000m,
                        BalanceAfter = 450000m,
                        TransactionDate = new DateTime(2024, 6, 15, 9, 0, 0, DateTimeKind.Utc),
                        Description = "Opening balance",
                        Status = "Completed"
                    });
            });
        }
    }
}
