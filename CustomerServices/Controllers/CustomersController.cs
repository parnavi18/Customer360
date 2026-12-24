using CustomerServices.DTOs;
using CustomerServices.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CustomerServices.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomersController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        // GET: api/customers
        [HttpGet]
        public async Task<IActionResult> GetCustomers()
        {
            var customers =
                await _customerService.GetAllCustomersAsync();

            return Ok(customers);
        }

        // GET: api/customers/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCustomer(int id)
        {
            var customer =
                await _customerService.GetCustomerByIdAsync(id);

            if (customer == null)
                return NotFound();

            return Ok(customer);
        }

        // POST: api/customers
        [HttpPost]
        public async Task<IActionResult> CreateCustomer(
            [FromBody] CreateCustomerDto dto)
        {
            var customer =
                await _customerService.CreateCustomerAsync(dto);

            return CreatedAtAction(
                nameof(GetCustomer),
                new { id = customer.CustomerId },
                customer);
        }

        // PUT: api/customers/1
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateCustomer(
            int id, [FromBody] UpdateCustomerDto dto)
        {
            var updated =
                await _customerService.UpdateCustomerAsync(id, dto);

            if (!updated)
                return NotFound();

            return NoContent();
        }

        // DELETE: api/customers/1
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var deleted =
                await _customerService.DeleteCustomerAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }

        // GET: api/customers/search?name=Rahul
        [HttpGet("search")]
        public async Task<IActionResult> SearchCustomers(
            [FromQuery] string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("Customer name is required.");

            var customers =
                await _customerService.SearchCustomersAsync(name);

            return Ok(customers);
        }
        // GET: api/customers/dashboard
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var dashboard = await _customerService.GetDashboardAsync();

            return Ok(dashboard);
        }
    }
}