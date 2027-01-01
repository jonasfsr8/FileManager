using FileManager.Application.Dtos;

namespace FileManager.Application.Interfaces;

public interface IJobService
{
    Task<IReadOnlyList<JobDto>> ListAsync(Guid? fileId, CancellationToken ct);
    Task<JobDto?> GetAsync(Guid id, CancellationToken ct);
}

public interface IJobProcessor
{
    Task<bool> ProcessNextAsync(CancellationToken ct);
}