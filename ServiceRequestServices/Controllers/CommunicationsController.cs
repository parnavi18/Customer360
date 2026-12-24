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
[Route("api/customers/{customerId:int}/communications")]
[Authorize]
public class CommunicationsController(
    ServiceCommunicationsDb db, CustomerClient customers, ComplaintClient complaints) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetHistory(int customerId)
    {
        var allowed = User.IsInRole("Officer") || User.IsInRole("Service") ||
                      User.IsInRole("Customer") && User.UserId() == customerId;
        if (!allowed) return Forbid();

        var history = await db.Communications.AsNoTracking()
            .Where(c => c.CustomerId == customerId)
            .OrderByDescending(c => c.SentAt)
            .Select(c => new
            {
                c.Id,
                c.CustomerId,
                c.RequestId,
                c.ComplaintId,
                c.Channel,
                c.Subject,
                c.Message,
                c.SentAt
            })
            .ToListAsync();
        return Ok(history);
    }

    [HttpPost]
    [Authorize(Roles = "Service,Officer")]
    public async Task<IActionResult> Add(int customerId, CommunicationDto dto)
    {
        if (dto.EventId != null &&
            await db.Communications.AnyAsync(c => c.EventId == dto.EventId))
            return Ok(); // already saved

        if (!await customers.Exists(customerId))
            return BadRequest("Customer not found.");

        if (dto.RequestId != null && !await db.ServiceRequests.AnyAsync(
                r => r.Id == dto.RequestId && r.CustomerId == customerId))
            return BadRequest("Request does not belong to this customer.");

        if (dto.ComplaintId != null &&
            !await complaints.BelongsTo(dto.ComplaintId.Value, customerId))
            return BadRequest("Complaint does not belong to this customer.");

        db.Communications.Add(new Communication
        {
            CustomerId = customerId,
            RequestId = dto.RequestId,
            ComplaintId = dto.ComplaintId,
            EventId = dto.EventId,
            Channel = dto.Channel,
            Subject = dto.Subject,
            Message = dto.Message
        });
        await db.SaveChangesAsync();
        return StatusCode(StatusCodes.Status201Created);
    }
}
