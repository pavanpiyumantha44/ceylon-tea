using CeylonTea.API.Data;
using CeylonTea.API.Models.Entities;
using CeylonTea.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CeylonTea.API.Repositories.Implementations;

public class WorkerRepository : IWorkerRepository
{
    private readonly AppDbContext _context;

    public WorkerRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Worker?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Workers
            .FirstOrDefaultAsync(w => w.Id == id, cancellationToken);
    }

    public async Task<(IEnumerable<Worker> Workers, int TotalCount)> GetAllAsync(
        int page, 
        int pageSize, 
        string? search, 
        CancellationToken cancellationToken = default)
    {
        var query = _context.Workers.AsQueryable();

        // Search filter
        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.ToLower();
            query = query.Where(w =>
                w.FirstName.ToLower().Contains(search) ||
                w.LastName.ToLower().Contains(search) ||
                w.Nic.ToLower().Contains(search) ||
                w.ContactNumber.Contains(search));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var workers = await query
            .OrderByDescending(w => w.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (workers, totalCount);
    }

    public async Task<Worker?> GetByNicAsync(string nic, CancellationToken cancellationToken = default)
    {
        return await _context.Workers
            .FirstOrDefaultAsync(w => w.Nic == nic, cancellationToken);
    }

    public async Task<Worker> CreateAsync(Worker worker, CancellationToken cancellationToken = default)
    {
        await _context.Workers.AddAsync(worker, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return worker;
    }

    public async Task<Worker> UpdateAsync(Worker worker, CancellationToken cancellationToken = default)
    {
        _context.Workers.Update(worker);
        await _context.SaveChangesAsync(cancellationToken);
        return worker;
    }

    public async Task DeleteAsync(Worker worker, CancellationToken cancellationToken = default)
    {
        worker.IsDeleted = true;
        _context.Workers.Update(worker);
        await _context.SaveChangesAsync(cancellationToken);
    }
}