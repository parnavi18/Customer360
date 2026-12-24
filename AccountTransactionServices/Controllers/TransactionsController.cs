using AccountTransactionServices.Data;
using AccountTransactionServices.DTOs;
using AccountTransactionServices.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AccountTransactionServices.Controllers
{
    [ApiController]
    [Route("api/transactions")]
    public class TransactionsController : ControllerBase
    {
        private readonly BankingDbContext _dbContext;

        public TransactionsController(BankingDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        [ProducesResponseType<object>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTransactions(
            [FromQuery] int? accountId,
            [FromQuery] int? customerId,
            [FromQuery] string? transactionType,
            [FromQuery] string? status,
            [FromQuery] DateTime? from,
            [FromQuery] DateTime? to,
            [FromQuery] string? search,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            if (page < 1 || pageSize < 1 || pageSize > 100)
            {
                return BadRequest(new { message = "Page must be at least 1; pageSize must be between 1 and 100." });
            }

            var query = _dbContext.Transactions
                .AsNoTracking()
                .Include(transaction => transaction.Account)
                .AsQueryable();

            if (accountId.HasValue)
            {
                query = query.Where(transaction => transaction.AccountId == accountId.Value);
            }

            if (customerId.HasValue)
            {
                query = query.Where(transaction => transaction.Account != null && transaction.Account.CustomerId == customerId.Value);
            }

            if (!string.IsNullOrWhiteSpace(transactionType))
            {
                query = query.Where(transaction => transaction.TransactionType == transactionType.Trim());
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(transaction => transaction.Status == status.Trim());
            }

            if (from.HasValue)
            {
                query = query.Where(transaction => transaction.TransactionDate >= from.Value);
            }

            if (to.HasValue)
            {
                query = query.Where(transaction => transaction.TransactionDate <= to.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(transaction =>
                    transaction.TransactionReference.Contains(term) ||
                    transaction.Description.Contains(term) ||
                    transaction.TransactionType.Contains(term));
            }

            var totalCount = await query.CountAsync();
            var transactions = await query
                .OrderByDescending(transaction => transaction.TransactionDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(transaction => new TransactionSummaryDto
                {
                    Id = transaction.Id,
                    AccountId = transaction.AccountId,
                    AccountNumber = transaction.Account != null ? transaction.Account.AccountNumber : string.Empty,
                    TransactionReference = transaction.TransactionReference,
                    TransactionType = transaction.TransactionType,
                    Amount = transaction.Amount,
                    BalanceAfter = transaction.BalanceAfter,
                    TransactionDate = transaction.TransactionDate,
                    Description = transaction.Description,
                    Status = transaction.Status
                })
                .ToListAsync();

            return Ok(new
            {
                items = transactions,
                page,
                pageSize,
                totalCount,
                totalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            });
        }

        [HttpGet("search")]
        [ProducesResponseType<object>(StatusCodes.Status200OK)]
        public Task<IActionResult> Search(
            [FromQuery] int? accountId,
            [FromQuery] int? customerId,
            [FromQuery] string? transactionType,
            [FromQuery] string? status,
            [FromQuery] DateTime? from,
            [FromQuery] DateTime? to,
            [FromQuery] string? search,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            return GetTransactions(accountId, customerId, transactionType, status, from, to, search, page, pageSize);
        }

        [HttpGet("account/{accountId:int}")]
        [ProducesResponseType<List<TransactionSummaryDto>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAccountTransactions(int accountId)
        {
            var account = await _dbContext.Accounts.AsNoTracking().SingleOrDefaultAsync(item => item.Id == accountId);
            if (account is null)
            {
                return NotFound(new { message = "Account not found." });
            }

            var transactions = await _dbContext.Transactions
                .AsNoTracking()
                .Where(transaction => transaction.AccountId == accountId)
                .OrderByDescending(transaction => transaction.TransactionDate)
                .Select(transaction => new TransactionSummaryDto
                {
                    Id = transaction.Id,
                    AccountId = transaction.AccountId,
                    AccountNumber = account.AccountNumber,
                    TransactionReference = transaction.TransactionReference,
                    TransactionType = transaction.TransactionType,
                    Amount = transaction.Amount,
                    BalanceAfter = transaction.BalanceAfter,
                    TransactionDate = transaction.TransactionDate,
                    Description = transaction.Description,
                    Status = transaction.Status
                })
                .ToListAsync();

            return Ok(transactions);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType<TransactionSummaryDto>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTransaction(int id)
        {
            var transaction = await _dbContext.Transactions
                .AsNoTracking()
                .Include(item => item.Account)
                .Where(item => item.Id == id)
                .Select(item => new TransactionSummaryDto
                {
                    Id = item.Id,
                    AccountId = item.AccountId,
                    AccountNumber = item.Account != null ? item.Account.AccountNumber : string.Empty,
                    TransactionReference = item.TransactionReference,
                    TransactionType = item.TransactionType,
                    Amount = item.Amount,
                    BalanceAfter = item.BalanceAfter,
                    TransactionDate = item.TransactionDate,
                    Description = item.Description,
                    Status = item.Status
                })
                .SingleOrDefaultAsync();

            return transaction is null ? NotFound(new { message = "Transaction not found." }) : Ok(transaction);
        }

        [HttpPost]
        [ProducesResponseType<Transaction>(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CreateTransaction([FromBody] CreateTransactionRequest request)
        {
            if (request.Amount <= 0)
            {
                return BadRequest(new { message = "Amount must be greater than zero." });
            }

            var normalizedType = request.TransactionType?.Trim();
            if (!string.Equals(normalizedType, "Credit", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(normalizedType, "Debit", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = "TransactionType must be Credit or Debit." });
            }

            var account = await _dbContext.Accounts.FindAsync(request.AccountId);
            if (account is null)
            {
                return NotFound(new { message = "Account not found." });
            }

            normalizedType = char.ToUpperInvariant(normalizedType[0]) + normalizedType.Substring(1).ToLowerInvariant();

            if (normalizedType == "Debit" && account.Balance < request.Amount)
            {
                return BadRequest(new { message = "Insufficient balance." });
            }

            account.Balance = normalizedType == "Credit"
                ? account.Balance + request.Amount
                : account.Balance - request.Amount;

            var transaction = new Transaction
            {
                AccountId = account.Id,
                TransactionReference = $"TXN-{Guid.NewGuid():N}".ToUpperInvariant(),
                TransactionType = normalizedType,
                Amount = request.Amount,
                BalanceAfter = account.Balance,
                TransactionDate = DateTime.UtcNow,
                Description = request.Description?.Trim() ?? string.Empty,
                Status = "Completed"
            };

            _dbContext.Transactions.Add(transaction);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTransaction), new { id = transaction.Id }, transaction);
        }

        public record CreateTransactionRequest(int AccountId, string? TransactionType, decimal Amount, string? Description);
    }
}
