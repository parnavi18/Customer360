using ComplaintServices.Data;
using ComplaintServices.DTOs;
using ComplaintServices.Entities;
using ComplaintServices.Enums;
using ComplaintServices.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComplaintServices.Controllers;

[ApiController]
[Route("api/complaints")]
public class ComplaintsController : ControllerBase
{
    private readonly ComplaintDbContext _db;
    private readonly ComplaintWorkflowService _workflow;
    private readonly SlaCalculatorService _sla;

    public ComplaintsController(
        ComplaintDbContext db,
        ComplaintWorkflowService workflow,
        SlaCalculatorService sla)
    {
        _db = db;
        _workflow = workflow;
        _sla = sla;
    }

    // POST api/complaints
    [HttpPost]
    public async Task<ActionResult<ComplaintDetailDto>> Create(CreateComplaintDto dto)
    {
        var now = DateTime.UtcNow;
        var (resolutionHours, _, dueAt) = await _sla.CalculateDueDateAsync(dto.Category, dto.Priority, now);

        var count = await _db.Complaints.CountAsync();
        var complaint = new Complaint
        {
            TicketNumber = $"CMP-{now.Year}-{(count + 1):D4}",
            CustomerId = dto.CustomerId,
            AccountId = dto.AccountId,
            Category = dto.Category,
            SubCategory = dto.SubCategory,
            Subject = dto.Subject,
            Description = dto.Description,
            Priority = dto.Priority,
            Status = ComplaintStatus.Open,
            DueAt = dueAt,
            CreatedAt = now,
            UpdatedAt = now
        };

        complaint.History.Add(new ComplaintHistory
        {
            Action = "Created",
            NewValue = ComplaintStatus.Open.ToString(),
            ChangedBy = User.Identity?.Name ?? "system",
            Notes = $"SLA due in {resolutionHours} hours.",
            ChangedAt = now
        });

        _db.Complaints.Add(complaint);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = complaint.Id }, MapDetail(complaint));
    }

    // GET api/complaints
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ComplaintSummaryDto>>> GetAll(
        [FromQuery] Guid? customerId,
        [FromQuery] ComplaintStatus? status,
        [FromQuery] ComplaintPriority? priority,
        [FromQuery] bool breachedOnly = false)
    {
        var query = _db.Complaints.AsNoTracking().AsQueryable();

        if (customerId.HasValue) query = query.Where(c => c.CustomerId == customerId.Value);
        if (status.HasValue) query = query.Where(c => c.Status == status.Value);
        if (priority.HasValue) query = query.Where(c => c.Priority == priority.Value);
        if (breachedOnly) query = query.Where(c => c.ResolvedAt == null && c.DueAt < DateTime.UtcNow);

        var items = await query
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        return Ok(items.Select(MapSummary));
    }

    // GET api/complaints/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ComplaintDetailDto>> GetById(Guid id)
    {
        var complaint = await _db.Complaints
            .AsNoTracking()
            .Include(c => c.History.OrderByDescending(h => h.ChangedAt))
            .FirstOrDefaultAsync(c => c.Id == id);

        if (complaint is null) return NotFound();
        return Ok(MapDetail(complaint));
    }

    // PATCH api/complaints/{id}/assign
    [HttpPatch("{id:guid}/assign")]
    public async Task<IActionResult> Assign(Guid id, AssignComplaintDto dto)
    {
        var complaint = await _db.Complaints.FindAsync(id);
        if (complaint is null) return NotFound();

        var oldAssignee = complaint.AssignedToUserId;
        complaint.AssignedToUserId = dto.AssignedToUserId;
        complaint.UpdatedAt = DateTime.UtcNow;

        _db.ComplaintHistories.Add(new ComplaintHistory
        {
            ComplaintId = complaint.Id,
            Action = "Assigned",
            OldValue = oldAssignee,
            NewValue = dto.AssignedToUserId,
            ChangedBy = User.Identity?.Name ?? "system"
        });

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // PATCH api/complaints/{id}/status
    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, UpdateStatusDto dto)
    {
        var complaint = await _db.Complaints.FindAsync(id);
        if (complaint is null) return NotFound();

        if (!_workflow.CanTransition(complaint.Status, dto.Status))
        {
            return Conflict(new ProblemDetails
            {
                Title = "Invalid status transition",
                Detail = $"Cannot move complaint from {complaint.Status} to {dto.Status}."
            });
        }

        if (dto.Status == ComplaintStatus.Resolved && string.IsNullOrWhiteSpace(complaint.ResolutionSummary))
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Resolution summary required",
                Detail = "Use POST /api/complaints/{id}/resolve to record resolution notes."
            });
        }

        var oldStatus = complaint.Status;
        complaint.Status = dto.Status;
        complaint.UpdatedAt = DateTime.UtcNow;

        _db.ComplaintHistories.Add(new ComplaintHistory
        {
            ComplaintId = complaint.Id,
            Action = "StatusChanged",
            OldValue = oldStatus.ToString(),
            NewValue = dto.Status.ToString(),
            ChangedBy = User.Identity?.Name ?? "system",
            Notes = dto.Notes
        });

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // POST api/complaints/{id}/resolve
    [HttpPost("{id:guid}/resolve")]
    public async Task<IActionResult> Resolve(Guid id, ResolveComplaintDto dto)
    {
        var complaint = await _db.Complaints.FindAsync(id);
        if (complaint is null) return NotFound();

        if (!_workflow.CanTransition(complaint.Status, ComplaintStatus.Resolved))
        {
            return Conflict(new ProblemDetails
            {
                Title = "Invalid status transition",
                Detail = $"Cannot resolve complaint from {complaint.Status}."
            });
        }

        var oldStatus = complaint.Status;
        complaint.Status = ComplaintStatus.Resolved;
        complaint.ResolutionSummary = dto.ResolutionSummary;
        complaint.ResolvedAt = DateTime.UtcNow;
        complaint.UpdatedAt = DateTime.UtcNow;

        _db.ComplaintHistories.Add(new ComplaintHistory
        {
            ComplaintId = complaint.Id,
            Action = "Resolved",
            OldValue = oldStatus.ToString(),
            NewValue = ComplaintStatus.Resolved.ToString(),
            ChangedBy = User.Identity?.Name ?? "system",
            Notes = dto.ResolutionSummary
        });

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // GET api/complaints/by-customer/{customerId}/360
    [HttpGet("by-customer/{customerId:guid}/360")]
    public async Task<ActionResult<CustomerComplaint360Dto>> GetCustomer360(Guid customerId)
    {
        var items = await _db.Complaints
            .AsNoTracking()
            .Where(c => c.CustomerId == customerId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        var openCount = items.Count(c => !_workflow.IsTerminalOrResolved(c.Status));
        var breachedCount = items.Count(c => _sla.IsBreached(c.DueAt, c.ResolvedAt));
        var recent = items.Take(5).Select(MapSummary).ToList();

        return Ok(new CustomerComplaint360Dto(customerId, openCount, breachedCount, recent));
    }

    // GET api/complaints/sla-summary
    [HttpGet("sla-summary")]
    public async Task<ActionResult<SlaSummaryDto>> GetSlaSummary()
    {
        var now = DateTime.UtcNow;
        var soon = now.AddHours(4);

        var open = await _db.Complaints.CountAsync(c => c.Status == ComplaintStatus.Open);
        var inProgress = await _db.Complaints.CountAsync(c => c.Status == ComplaintStatus.InProgress);
        var escalated = await _db.Complaints.CountAsync(c => c.Status == ComplaintStatus.Escalated);
        var breached = await _db.Complaints.CountAsync(c => c.ResolvedAt == null && c.DueAt < now);
        var dueSoon = await _db.Complaints.CountAsync(c => c.ResolvedAt == null && c.DueAt >= now && c.DueAt <= soon);

        return Ok(new SlaSummaryDto(open, inProgress, escalated, breached, dueSoon));
    }

    private ComplaintSummaryDto MapSummary(Complaint c) => new(
        c.Id,
        c.TicketNumber,
        c.Subject,
        c.Priority,
        c.Status,
        c.AssignedToUserId,
        c.DueAt,
        _sla.IsBreached(c.DueAt, c.ResolvedAt),
        _sla.IsAtRisk(c.DueAt, c.ResolvedAt)
    );

    private ComplaintDetailDto MapDetail(Complaint c) => new(
        c.Id,
        c.TicketNumber,
        c.CustomerId,
        c.AccountId,
        c.Category,
        c.SubCategory,
        c.Subject,
        c.Description,
        c.Priority,
        c.Status,
        c.AssignedToUserId,
        c.DueAt,
        c.ResolvedAt,
        c.ResolutionSummary,
        c.CreatedAt,
        c.UpdatedAt,
        _sla.IsBreached(c.DueAt, c.ResolvedAt),
        c.History.Select(h => new ComplaintHistoryDto(
            h.Id, h.Action, h.OldValue, h.NewValue, h.ChangedBy, h.Notes, h.ChangedAt
        )).ToList()
    );
}
