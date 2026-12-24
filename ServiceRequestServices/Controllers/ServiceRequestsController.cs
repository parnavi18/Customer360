using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceRequestServices.Clients;
using ServiceRequestServices.Data;
using ServiceRequestServices.Dtos;
using ServiceRequestServices.Models;
using Shared;
using System;

namespace ServiceRequestServices.Controllers;

[ApiController]
[Route("api/service-requests")]
[Authorize]
public class ServiceRequestsController(
    ServiceCommunicationsDb db, CustomerClient customers, AccountClient accounts) : ControllerBase
{
    // Assumes the token's "sub" equals CustomerId for customers.
    private bool CanAccess(int customerId) =>
        User.IsInRole("Officer") || User.IsInRole("Service") ||
        User.IsInRole("Customer") && User.UserId() == customerId;

    [HttpPost]
    [Authorize(Roles = "Customer,Officer")]
    public async Task<IActionResult> Create(CreateRequestDto dto)
    {
        if (!CanAccess(dto.CustomerId)) return Forbid();
        if (!await customers.Exists(dto.CustomerId))
            return BadRequest("Customer not found.");

        // Every request type here needs an account.
        if (dto.AccountId is null ||
            !await accounts.BelongsTo(dto.AccountId.Value, dto.CustomerId))
            return BadRequest("A valid account of this customer is required.");

        var request = new ServiceRequest
        {
            CustomerId = dto.CustomerId,
            AccountId = (int)dto.AccountId,
            Type = dto.Type,
            Details = dto.Details
        };
        db.ServiceRequests.Add(request);
        Log(request, "Request received", "Your request has been submitted.");
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = request.Id }, ToResponse(request));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(int? customerId, string? status)
    {
        if (User.IsInRole("Customer")) customerId ??= User.UserId();
        if (customerId is int cid && !CanAccess(cid)) return Forbid();
        if (customerId is null && !User.IsInRole("Officer") && !User.IsInRole("Service"))
            return Forbid();

        var query = db.ServiceRequests.AsNoTracking();
        if (customerId != null) query = query.Where(r => r.CustomerId == customerId);
        if (status != null) query = query.Where(r => r.Status == status);

        var list = await query.OrderByDescending(r => r.CreatedAt).ToListAsync();
        return Ok(list.Select(ToResponse));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var request = await db.ServiceRequests.FindAsync(id);
        if (request is null) return NotFound();
        if (!CanAccess(request.CustomerId)) return Forbid();
        return Ok(ToResponse(request));
    }

    [HttpPut("{id:int}/approve")]
    [Authorize(Roles = "Officer")]
    public Task<IActionResult> Approve(int id, DecisionDto dto) =>
        Decide(id, "Approved", dto.Remarks);

    [HttpPut("{id:int}/reject")]
    [Authorize(Roles = "Officer")]
    public Task<IActionResult> Reject(int id, DecisionDto dto) =>
        Decide(id, "Rejected", dto.Remarks);

    [HttpPut("{id:int}/status")]
    [Authorize(Roles = "Officer")]
    public async Task<IActionResult> UpdateStatus(int id, StatusDto dto)
    {
        var request = await db.ServiceRequests.FindAsync(id);
        if (request is null) return NotFound();

        var next = dto.Status;
        var allowed =
            request.Status == "Approved" && next == "InProgress" ||
            request.Status == "InProgress" && next == "Completed";
        if (!allowed) return Conflict($"Cannot move from {request.Status} to {next}.");

        request.Status = next;
        Log(request, "Request updated", $"Your request is now {next}.");
        await db.SaveChangesAsync();
        return Ok(ToResponse(request));
    }

    private async Task<IActionResult> Decide(int id, string decision, string? remarks)
    {
        var request = await db.ServiceRequests.FindAsync(id);
        if (request is null) return NotFound();
        if (request.Status != "Pending")
            return Conflict("Only pending requests can be decided.");

        request.Status = decision;
        request.Approvals.Add(new RequestApproval
        {
            ApproverId = User.UserId(),
            Decision = decision,
            Remarks = remarks
        });
        Log(request, $"Request {decision}", $"Your request was {decision.ToLower()}.");
        await db.SaveChangesAsync();
        return Ok(ToResponse(request));
    }

    private static void Log(ServiceRequest request, string subject, string message) =>
        request.Communications.Add(new Communication
        {
            CustomerId = request.CustomerId,
            Channel = "System",
            Subject = subject,
            Message = message
        });

    private static object ToResponse(ServiceRequest r) => new
    {
        r.Id,
        r.CustomerId,
        r.AccountId,
        r.Type,
        r.Status,
        r.Details,
        r.CreatedAt
    };
}