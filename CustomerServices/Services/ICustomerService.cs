using CustomerServices.DTOs;

namespace CustomerServices.Services
{
    public interface ICustomerService
    {
        Task<IEnumerable<CustomerResponseDto>> GetAllCustomersAsync();
        Task<CustomerDashboardDto> GetDashboardAsync();

        Task<CustomerResponseDto?> GetCustomerByIdAsync(int id);

        Task<CustomerResponseDto> CreateCustomerAsync(
            CreateCustomerDto dto);

        Task<bool> UpdateCustomerAsync(
            int id, UpdateCustomerDto dto);

        Task<bool> DeleteCustomerAsync(int id);

        Task<IEnumerable<CustomerResponseDto>> SearchCustomersAsync(
            string name);
    }
}