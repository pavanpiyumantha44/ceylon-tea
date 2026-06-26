using System.Security.Claims;
using CeylonTea.API.Constants;
using CeylonTea.API.Models.DTOs;
using CeylonTea.API.Models.DTOs.Worker;
using CeylonTea.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CeylonTea.API.Controllers;

[ApiController]
[Route("api/workers")]
[Authorize]
public class WorkerController : ControllerBase
{
    private readonly IWorkerService _workerService;

    public WorkerController(IWorkerService workerService)
    {
        _workerService = workerService;
    }

    [HttpGet]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Manager}")]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _workerService.GetAllAsync(page, pageSize, search, cancellationToken);
        return Ok(ApiResponse<WorkerListResponse>.Ok(result, "Workers retrieved successfully."));
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Manager}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken = default)
    {
        var result = await _workerService.GetByIdAsync(id, cancellationToken);
        return Ok(ApiResponse<WorkerResponse>.Ok(result, "Worker retrieved successfully."));
    }

    [HttpPost]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Manager}")]
    public async Task<IActionResult> Create(
        [FromBody] CreateWorkerRequest request,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();
        var result = await _workerService.CreateAsync(request, userId, cancellationToken);
        return StatusCode(201, ApiResponse<WorkerResponse>.Ok(result, "Worker created successfully."));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Manager}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateWorkerRequest request,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();
        var result = await _workerService.UpdateAsync(id, request, userId, cancellationToken);
        return Ok(ApiResponse<WorkerResponse>.Ok(result, "Worker updated successfully."));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();
        await _workerService.DeleteAsync(id, userId, cancellationToken);
        return Ok(ApiResponse<string>.Ok(null, "Worker deleted successfully."));
    }

    [HttpPatch("{id:guid}/toggle-status")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Manager}")]
    public async Task<IActionResult> ToggleStatus(Guid id, CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();
        var result = await _workerService.ToggleActiveStatusAsync(id, userId, cancellationToken);
        return Ok(ApiResponse<WorkerResponse>.Ok(result, "Worker status updated successfully."));
    }

    // ── Private Helpers ────────────────────────────────────────────────────────

    private string GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("Invalid token.");
    }
}