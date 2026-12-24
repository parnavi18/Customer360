using CustomerServices.Data;
using CustomerServices.DTOs;
using CustomerServices.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomerServices.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly CustomerDbContext _context;

        public CustomerService(CustomerDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CustomerResponseDto>> GetAllCustomersAsync()
        {
            var customers = await _context.Customers
                .AsNoTracking()
                .OrderBy(c => c.CustomerId)
                .ToListAsync();

            return customers.Select(MapToDto).ToList();
        }

        public async Task<CustomerDashboardDto> GetDashboardAsync()
        {
            var totalCustomers = await _context.Customers.CountAsync();

            var recentCustomers = await _context.Customers
                .AsNoTracking()
                .OrderByDescending(c => c.CreatedAt)
                .Take(5)
                .ToListAsync();

            return new CustomerDashboardDto
            {
                TotalCustomers = totalCustomers,
                RecentCustomers = recentCustomers
                    .Select(MapToDto)
                    .ToList()
            };
        }

        public async Task<CustomerResponseDto?> GetCustomerByIdAsync(int id)
        {
            var customer = await _context.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CustomerId == id);

            return customer == null ? null : MapToDto(customer);
        }

        public async Task<CustomerResponseDto> CreateCustomerAsync(CreateCustomerDto dto)
        {
            var customer = new Customer
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Address = dto.Address,
                DateOfBirth = dto.DateOfBirth ?? DateTime.MinValue,
                CreatedAt = DateTime.UtcNow
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            return MapToDto(customer);
        }

        public async Task<bool> UpdateCustomerAsync(int id, UpdateCustomerDto dto)
        {
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.CustomerId == id);

            if (customer == null)
                return false;

            customer.FullName = dto.FullName;
            customer.Email = dto.Email;
            customer.PhoneNumber = dto.PhoneNumber;
            customer.Address = dto.Address;
            customer.DateOfBirth = dto.DateOfBirth ?? DateTime.MinValue;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteCustomerAsync(int id)
        {
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.CustomerId == id);

            if (customer == null)
                return false;

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<CustomerResponseDto>> SearchCustomersAsync(string name)
        {
            var customers = await _context.Customers
                .AsNoTracking()
                .Where(c => c.FullName.Contains(name))
                .OrderBy(c => c.CustomerId)
                .ToListAsync();

            return customers.Select(MapToDto).ToList();
        }

        private static CustomerResponseDto MapToDto(Customer customer)
        {
            return new CustomerResponseDto
            {
                CustomerId = customer.CustomerId,
                FullName = customer.FullName,
                Email = customer.Email,
                PhoneNumber = customer.PhoneNumber,
                Address = customer.Address,
                DateOfBirth = customer.DateOfBirth,
                CreatedAt = customer.CreatedAt
            };
        }
    }
}