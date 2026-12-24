using AccountTransactionServices.Data;
using AccountTransactionServices.DTOs;
using AccountTransactionServices.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AccountTransactionServices.Controllers
{
    [ApiController]
    [Route("api/accounts")]
    public class AccountsController : ControllerBase
    {
        private readonly BankingDbContext _dbContext;

        public AccountsController(BankingDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        [ProducesResponseType<List<Account>>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAccounts([FromQuery] int? customerId)
        {
            var query = _dbContext.Accounts.AsNoTracking();

            if (customerId.HasValue)
            {
                query = query.Where(account => account.CustomerId == customerId.Value);
            }

            var accounts = await query.OrderBy(account => account.AccountNumber).ToListAsync();
            return Ok(accounts);
        }

        [HttpGet("customer/{customerId:int}")]
        [ProducesResponseType<List<Account>>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCustomerAccounts(int customerId)
        {
            var accounts = await _dbContext.Accounts
                .AsNoTracking()
                .Where(account => account.CustomerId == customerId)
                .OrderBy(account => account.AccountNumber)
                .ToListAsync();

            return Ok(accounts);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType<Account>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAccount(int id)
        {
            var account = await _dbContext.Accounts.AsNoTracking().SingleOrDefaultAsync(item => item.Id == id);
            return account is null ? NotFound(new { message = "Account not found." }) : Ok(account);
        }

        [HttpGet("{id:int}/summary")]
        [ProducesResponseType<AccountSummaryDto>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAccountSummary(int id)
        {
            var account = await _dbContext.Accounts.AsNoTracking().SingleOrDefaultAsync(item => item.Id == id);
            if (account is null)
            {
                return NotFound(new { message = "Account not found." });
            }

            var transactions = await _dbContext.Transactions
                .AsNoTracking()
                .Where(transaction => transaction.AccountId == id)
                .ToListAsync();

            var summary = new AccountSummaryDto
            {
                AccountId = account.Id,
                CustomerId = account.CustomerId,
                AccountNumber = account.AccountNumber,
                AccountType = account.AccountType,
                CurrentBalance = account.Balance,
                TotalCredits = transactions
                    .Where(transaction => transaction.Status == "Completed" && transaction.TransactionType == "Credit")
                    .Sum(transaction => transaction.Amount),
                TotalDebits = transactions
                    .Where(transaction => transaction.Status == "Completed" && transaction.TransactionType == "Debit")
                    .Sum(transaction => transaction.Amount),
                TransactionCount = transactions.Count,
                Currency = account.Currency,
                Status = account.Status
            };

            return Ok(summary);
        }

        [HttpPost]
        [ProducesResponseType<Account>(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CreateAccount([FromBody] CreateAccountRequest request)
        {
            if (request.CustomerId <= 0 || string.IsNullOrWhiteSpace(request.AccountNumber))
            {
                return BadRequest(new { message = "CustomerId and AccountNumber are required." });
            }

            var accountNumber = request.AccountNumber.Trim();
            if (await _dbContext.Accounts.AnyAsync(account => account.AccountNumber == accountNumber))
            {
                return Conflict(new { message = "An account with this account number already exists." });
            }

            if (request.OpeningBalance < 0)
            {
                return BadRequest(new { message = "OpeningBalance cannot be negative." });
            }

            var account = new Account
            {
                CustomerId = request.CustomerId,
                AccountNumber = accountNumber,
                AccountType = string.IsNullOrWhiteSpace(request.AccountType) ? "Savings" : request.AccountType.Trim(),
                Balance = request.OpeningBalance,
                Currency = string.IsNullOrWhiteSpace(request.Currency) ? "INR" : request.Currency.Trim().ToUpperInvariant(),
                Status = "Active",
                OpenedAt = DateTime.UtcNow
            };

            _dbContext.Accounts.Add(account);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAccount), new { id = account.Id }, account);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType<Account>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateAccount(int id, [FromBody] UpdateAccountRequest request)
        {
            var account = await _dbContext.Accounts.FindAsync(id);
            if (account is null)
            {
                return NotFound(new { message = "Account not found." });
            }

            if (!string.IsNullOrWhiteSpace(request.AccountType))
            {
                account.AccountType = request.AccountType.Trim();
            }

            if (!string.IsNullOrWhiteSpace(request.Currency))
            {
                account.Currency = request.Currency.Trim().ToUpperInvariant();
            }

            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                account.Status = request.Status.Trim();
            }

            await _dbContext.SaveChangesAsync();
            return Ok(account);
        }

        public record CreateAccountRequest(
            int CustomerId,
            string AccountNumber,
            string? AccountType,
            decimal OpeningBalance,
            string? Currency);

        public record UpdateAccountRequest(string? AccountType, string? Currency, string? Status);
    }
}
