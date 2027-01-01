using FileManager.Domain;

namespace FileManager.Application.Interfaces;

public sealed record JobLease(Guid Id, Guid FileId, Guid LeaseId, string JobType, string StorageKey);

public interface IJobRepository
{
    Task<IReadOnlyList<Job>> ListAsync(Guid? fileId, CancellationToken ct);
    Task<Job?> GetAsync(Guid id, CancellationToken ct);
    Task<JobLease?> ClaimAsync(int maxAttempts, TimeSpan leaseDuration, CancellationToken ct);
    Task<bool> CompleteAsync(JobLease lease, string sha256, CancellationToken ct);
    Task<bool> FailAsync(JobLease lease, string error, int maxAttempts, CancellationToken ct);
}