using FileManager.Domain.Entities;
using FileManager.Domain;

namespace FileManager.Application.Interfaces
{
    public interface IFileRepository
    {
        Task<IReadOnlyList<FileRecord>> ListAsync(CancellationToken ct);
        Task<FileRecord?> GetAsync(Guid id, CancellationToken ct);
        Task AddAsync(FileRecord file, Job job, CancellationToken ct);
        Task DeleteAsync(FileRecord file, CancellationToken ct);
    }
}
