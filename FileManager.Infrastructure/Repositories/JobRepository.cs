using FileManager.Application.Interfaces;
using FileManager.Domain;
using FileManager.Domain.Entities;
using FileManager.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace FileManager.Infrastructure.Repositories;

public sealed class JobRepository(FileDbContext db) : IJobRepository
{
    public async Task<IReadOnlyList<Job>> ListAsync(Guid? fileId, CancellationToken ct)
    {
        var query = db.Jobs.AsNoTracking();
        if (fileId.HasValue) query = query.Where(x => x.FileId == fileId.Value);
        return await query.OrderByDescending(x => x.CreatedAt).ToListAsync(ct);
    }

    public Task<Job?> GetAsync(Guid id, CancellationToken ct) =>
        db.Jobs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<JobLease?> ClaimAsync(int maxAttempts, TimeSpan leaseDuration, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var now = DateTime.UtcNow;

        // Jobs whose last reservation expired cannot be retried after the limit.
        var exhausted = await db.Jobs.FromSqlInterpolated($@"
            SELECT * FROM dbo.Jobs WITH (UPDLOCK, READPAST, ROWLOCK)
            WHERE Status = 1 AND (LeaseUntil IS NULL OR LeaseUntil <= {now}) AND Attempts >= {maxAttempts}")
            .ToListAsync(ct);
        foreach (var old in exhausted)
        {
            old.Status = JobStates.Failed;
            old.CompletedAt = now;
            old.ErrorMessage = "Tempo de reserva esgotado.";
            old.LeaseId = null;
            old.LeaseUntil = null;
            await db.Files.Where(x => x.Id == old.FileId)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, FileStates.Failed), ct);
        }
        await db.SaveChangesAsync(ct);

        var candidates = await db.Jobs.FromSqlInterpolated($@"
            SELECT TOP (1) * FROM dbo.Jobs WITH (UPDLOCK, READPAST, ROWLOCK)
            WHERE Attempts < {maxAttempts}
              AND (Status = 0 OR (Status = 1 AND (LeaseUntil IS NULL OR LeaseUntil <= {now})))
            ORDER BY CreatedAt, Id").ToListAsync(ct);
        var job = candidates.FirstOrDefault();
        if (job is null)
        {
            await transaction.CommitAsync(ct);
            return null;
        }

        var leaseId = Guid.NewGuid();
        job.Status = JobStates.Running;
        job.Attempts++;
        job.LeaseId = leaseId;
        job.LeaseUntil = now.Add(leaseDuration);
        job.ErrorMessage = null;
        await db.SaveChangesAsync(ct);
        var file = await db.Files.AsNoTracking().SingleAsync(x => x.Id == job.FileId, ct);
        await db.Files.Where(x => x.Id == job.FileId)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, FileStates.Processing), ct);
        await transaction.CommitAsync(ct);
        return new JobLease(job.Id, job.FileId, leaseId, job.JobType, file.StorageKey);
    }

    public async Task<bool> CompleteAsync(JobLease lease, string sha256, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var now = DateTime.UtcNow;
        var updated = await db.Jobs.Where(x => x.Id == lease.Id &&
                x.Status == JobStates.Running && x.LeaseId == lease.LeaseId)
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.Status, JobStates.Completed)
                .SetProperty(x => x.CompletedAt, now)
                .SetProperty(x => x.ErrorMessage, (string?)null)
                .SetProperty(x => x.LeaseId, (Guid?)null)
                .SetProperty(x => x.LeaseUntil, (DateTime?)null), ct);
        if (updated == 0) return false;
        await db.Files.Where(x => x.Id == lease.FileId)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Sha256, sha256)
                .SetProperty(x => x.Status, FileStates.Processed), ct);
        await transaction.CommitAsync(ct);
        return true;
    }

    public async Task<bool> FailAsync(JobLease lease, string error, int maxAttempts, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var job = await db.Jobs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == lease.Id &&
            x.Status == JobStates.Running && x.LeaseId == lease.LeaseId, ct);
        if (job is null) return false;
        var failed = job.Attempts >= maxAttempts;
        DateTime? completedAt = failed ? DateTime.UtcNow : null;
        var updated = await db.Jobs.Where(x => x.Id == lease.Id &&
                x.Status == JobStates.Running && x.LeaseId == lease.LeaseId)
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.Status, failed ? JobStates.Failed : JobStates.Pending)
                .SetProperty(x => x.CompletedAt, completedAt)
                .SetProperty(x => x.ErrorMessage, error)
                .SetProperty(x => x.LeaseId, (Guid?)null)
                .SetProperty(x => x.LeaseUntil, (DateTime?)null), ct);
        if (updated == 0) return false;
        await db.Files.Where(x => x.Id == lease.FileId)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status,
                failed ? FileStates.Failed : FileStates.Received), ct);
        await transaction.CommitAsync(ct);
        return true;
    }
}