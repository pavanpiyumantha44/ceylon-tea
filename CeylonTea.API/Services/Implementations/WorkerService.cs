using CeylonTea.API.Models.DTOs.Worker;
using CeylonTea.API.Models.Entities;
using CeylonTea.API.Repositories.Interfaces;
using CeylonTea.API.Services.Interfaces;

namespace CeylonTea.API.Services.Implementations;

public class WorkerService : IWorkerService
{
    private readonly IWorkerRepository _workerRepository;
    private readonly ILogger<WorkerService> _logger;

    public WorkerService(IWorkerRepository workerRepository, ILogger<WorkerService> logger)
    {
        _workerRepository = workerRepository;
        _logger = logger;
    }

    public async Task<WorkerResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var worker = await _workerRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Worker with ID {id} was not found.");

        return MapToResponse(worker);
    }

    public async Task<WorkerListResponse> GetAllAsync(int page, int pageSize, string? search, CancellationToken cancellationToken = default)
    {
        var (workers, totalCount) = await _workerRepository.GetAllAsync(page, pageSize, search, cancellationToken);

        return new WorkerListResponse
        {
            Workers = workers.Select(MapToResponse).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<WorkerResponse> CreateAsync(CreateWorkerRequest request, string createdById, CancellationToken cancellationToken = default)
    {
        // Check NIC uniqueness
        var existingWorker = await _workerRepository.GetByNicAsync(request.Nic, cancellationToken);
        if (existingWorker is not null)
            throw new InvalidOperationException($"A worker with NIC {request.Nic} already exists.");

        var worker = new Worker
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Nic = request.Nic,
            ContactNumber = request.ContactNumber,
            Address = request.Address,
            Gender = request.Gender,
            JobType = request.JobType,
            DateOfBirth = request.DateOfBirth,
            JoinedDate = request.JoinedDate,
            IsActive = true,
            CreatedById = createdById,
            UpdatedById = createdById
        };

        var created = await _workerRepository.CreateAsync(worker, cancellationToken);

        _logger.LogInformation("Worker created: {WorkerId} by {UserId}", created.Id, createdById);

        return MapToResponse(created);
    }

    public async Task<WorkerResponse> UpdateAsync(Guid id, UpdateWorkerRequest request, string updatedById, CancellationToken cancellationToken = default)
    {
        var worker = await _workerRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Worker with ID {id} was not found.");

        worker.FirstName = request.FirstName;
        worker.LastName = request.LastName;
        worker.ContactNumber = request.ContactNumber;
        worker.Address = request.Address;
        worker.Gender = request.Gender;
        worker.JobType = request.JobType;
        worker.UpdatedById = updatedById;

        var updated = await _workerRepository.UpdateAsync(worker, cancellationToken);

        _logger.LogInformation("Worker updated: {WorkerId} by {UserId}", updated.Id, updatedById);

        return MapToResponse(updated);
    }

    public async Task DeleteAsync(Guid id, string deletedById, CancellationToken cancellationToken = default)
    {
        var worker = await _workerRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Worker with ID {id} was not found.");

        worker.UpdatedById = deletedById;

        await _workerRepository.DeleteAsync(worker, cancellationToken);

        _logger.LogInformation("Worker soft deleted: {WorkerId} by {UserId}", id, deletedById);
    }

    public async Task<WorkerResponse> ToggleActiveStatusAsync(Guid id, string updatedById, CancellationToken cancellationToken = default)
    {
        var worker = await _workerRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Worker with ID {id} was not found.");

        worker.IsActive = !worker.IsActive;
        worker.UpdatedById = updatedById;

        var updated = await _workerRepository.UpdateAsync(worker, cancellationToken);

        _logger.LogInformation("Worker {WorkerId} active status toggled to {Status} by {UserId}",
            id, updated.IsActive, updatedById);

        return MapToResponse(updated);
    }

    // ── Private Helpers ────────────────────────────────────────────────────────

    private static WorkerResponse MapToResponse(Worker worker)
    {
        return new WorkerResponse
        {
            Id = worker.Id,
            FirstName = worker.FirstName,
            LastName = worker.LastName,
            Nic = worker.Nic,
            ContactNumber = worker.ContactNumber,
            Address = worker.Address,
            Gender = worker.Gender.ToString(),
            JobType = worker.JobType.ToString(),
            DateOfBirth = worker.DateOfBirth,
            JoinedDate = worker.JoinedDate,
            IsActive = worker.IsActive,
            CreatedAt = worker.CreatedAt
        };
    }
}