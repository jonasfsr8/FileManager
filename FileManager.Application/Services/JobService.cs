using FileManager.Domain.Entities;
using System.Security.Cryptography;
using FileManager.Application.Dtos;
using FileManager.Application.Interfaces;
using FileManager.Domain;

namespace FileManager.Application.Services;

public sealed class JobService(IJobRepository repository) : IJobService
{
    private static JobDto Map(Job job) => new(job.Id, job.FileId, job.JobType, job.Status,
        job.CreatedAt, job.CompletedAt, job.Attempts, job.ErrorMessage);

    public async Task<IReadOnlyList<JobDto>> ListAsync(Guid? fileId, CancellationToken ct) =>
        (await repository.ListAsync(fileId, ct)).Select(Map).ToList();

    public async Task<JobDto?> GetAsync(Guid id, CancellationToken ct)
    {
        var job = await repository.GetAsync(id, ct);
        return job is null ? null : Map(job);
    }
}

public sealed class JobProcessor(IJobRepository repository, IFileStorage storage) : IJobProcessor
{
    public const int MaxAttempts = 3;
    private static readonly TimeSpan LeaseDuration = TimeSpan.FromMinutes(5);

    public async Task<bool> ProcessNextAsync(CancellationToken ct)
    {
        var lease = await repository.ClaimAsync(MaxAttempts, LeaseDuration, ct);
        if (lease is null) return false;

        string hash;
        try
        {
            if (lease.JobType != JobTypes.CalculateSha256)
                throw new InvalidOperationException("Tipo de Job desconhecido.");
            await using var stream = storage.OpenRead(lease.StorageKey);
            hash = Convert.ToHexString(await SHA256.HashDataAsync(stream, ct)).ToLowerInvariant();
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            await repository.FailAsync(lease, ex.Message, MaxAttempts, ct);
            return true;
        }

        await repository.CompleteAsync(lease, hash, ct);
        return true;
    }
}