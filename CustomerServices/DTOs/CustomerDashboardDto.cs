namespace CustomerServices.DTOs
{
    public class CustomerDashboardDto
    {
        public int TotalCustomers { get; set; }

        public List<CustomerResponseDto> RecentCustomers { get; set; }
            = new();
    }
}