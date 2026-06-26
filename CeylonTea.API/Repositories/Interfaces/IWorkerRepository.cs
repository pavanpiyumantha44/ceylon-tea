using CeylonTea.API.Models.Entities;

namespace CeylonTea.API.Repositories.Interfaces;

public interface IWorkerRepository
{
    Task<Worker?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(IEnumerable<Worker> Workers, int TotalCount)> GetAllAsync(int page, int pageSize, string? search, CancellationToken cancellationToken = default);
    Task<Worker?> GetByNicAsync(string nic, CancellationToken cancellationToken = default);
    Task<Worker> CreateAsync(Worker worker, CancellationToken cancellationToken = default);
    Task<Worker> UpdateAsync(Worker worker, CancellationToken cancellationToken = default);
    Task DeleteAsync(Worker worker, CancellationToken cancellationToken = default);
}