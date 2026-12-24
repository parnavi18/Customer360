using Microsoft.EntityFrameworkCore;

namespace ServiceRequestServices.Data
{
    public class ServiceCommunicationsDb(DbContextOptions<ServiceCommunicationsDb> options) : DbContext(options)
    {
        public DbSet<Models.Communication> Communications => Set<Models.Communication>();
        public DbSet<Models.ServiceRequest> ServiceRequests => Set<Models.ServiceRequest>();
        public DbSet<Models.RequestApproval> RequestApprovals => Set<Models.RequestApproval>();
    }
}
