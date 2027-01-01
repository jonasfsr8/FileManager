using FileManager.Application.Interfaces;
using FileManager.Domain.Entities;
using FileManager.Domain;
using FileManager.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace FileManager.Infrastructure.Repositories;

public sealed class FileRepository(FileDbContext db) : IFileRepository
{
    public async Task<IReadOnlyList<FileRecord>> ListAsync(CancellationToken ct) =>
        await db.Files.AsNoTracking().OrderByDescending(x => x.CreatedAt).ToListAsync(ct);

    public Task<FileRecord?> GetAsync(Guid id, CancellationToken ct) =>
        db.Files.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task AddAsync(FileRecord file, Job job, CancellationToken ct)
    {
        db.Files.Add(file);
        db.Jobs.Add(job);
            await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(FileRecord file, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        await db.Jobs.Where(x => x.FileId == file.Id).ExecuteDeleteAsync(ct);
        db.Files.Remove(file);
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
    }
}