using ComplaintServices.Entities;
using ComplaintServices.Enums;
using Microsoft.EntityFrameworkCore;

namespace ComplaintServices.Data;

public class ComplaintDbContext : DbContext
{
    public ComplaintDbContext(DbContextOptions<ComplaintDbContext> options) : base(options) { }

    public DbSet<Complaint> Complaints => Set<Complaint>();
    public DbSet<ComplaintHistory> ComplaintHistories => Set<ComplaintHistory>();
    public DbSet<SlaPolicy> SlaPolicies => Set<SlaPolicy>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("complaints");

        modelBuilder.Entity<Complaint>(entity =>
        {
            entity.HasIndex(x => x.TicketNumber).IsUnique();
            entity.HasIndex(x => new { x.CustomerId, x.Status });
            entity.HasIndex(x => x.DueAt);

            entity.HasMany(x => x.History)
                  .WithOne(h => h.Complaint)
                  .HasForeignKey(h => h.ComplaintId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<SlaPolicy>().HasData(
            new SlaPolicy { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Category = "*", Priority = ComplaintPriority.Critical, ResolutionHours = 4, EscalationHours = 2 },
            new SlaPolicy { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Category = "*", Priority = ComplaintPriority.High, ResolutionHours = 24, EscalationHours = 12 },
            new SlaPolicy { Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), Category = "*", Priority = ComplaintPriority.Medium, ResolutionHours = 72, EscalationHours = 48 },
            new SlaPolicy { Id = Guid.Parse("44444444-4444-4444-4444-444444444444"), Category = "*", Priority = ComplaintPriority.Low, ResolutionHours = 120, EscalationHours = 96 }
        );
    }
}
