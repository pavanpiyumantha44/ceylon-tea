using CeylonTea.API.Models.DTOs.Worker;

namespace CeylonTea.API.Services.Interfaces;

public interface IWorkerService
{
    Task<WorkerResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<WorkerListResponse> GetAllAsync(int page, int pageSize, string? search, CancellationToken cancellationToken = default);
    Task<WorkerResponse> CreateAsync(CreateWorkerRequest request, string createdById, CancellationToken cancellationToken = default);
    Task<WorkerResponse> UpdateAsync(Guid id, UpdateWorkerRequest request, string updatedById, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, string deletedById, CancellationToken cancellationToken = default);
    Task<WorkerResponse> ToggleActiveStatusAsync(Guid id, string updatedById, CancellationToken cancellationToken = default);
}