using FileManager.Application.Dtos;
using FileManager.Application.Interfaces;
using FileManager.Domain.Entities;
using FileManager.Domain;

namespace FileManager.Application.Services;

public sealed class FileService(IFileRepository repository, IFileStorage storage) : IFileService
{
    private static FileDto Map(FileRecord file) => new(file.Id, file.OriginalName, file.ContentType, file.SizeBytes, file.CreatedAt, file.Status, file.Sha256);

    public async Task<IReadOnlyList<FileDto>> ListAsync(CancellationToken ct) =>
        (await repository.ListAsync(ct)).Select(Map).ToList();

    public async Task<FileDto?> GetAsync(Guid id, CancellationToken ct)
    {
        var file = await repository.GetAsync(id, ct);
        return file is null ? null : Map(file);
    }

    public async Task<FileDto> UploadAsync(string name, string? contentType, long size, Stream content, CancellationToken ct)
    {
        var file = new FileRecord
        {
            OriginalName = Path.GetFileName(name),
            ContentType = contentType,
            SizeBytes = size,
            StorageKey = Guid.NewGuid().ToString("N")
        };
        await storage.SaveAsync(file.StorageKey, content, ct);
        try
        {
            var job = new Job { FileId = file.Id, JobType = JobTypes.CalculateSha256, Status = JobStates.Pending };
            await repository.AddAsync(file, job, ct);
        }
        catch
        {
            storage.Delete(file.StorageKey);
            throw;
        }
        return Map(file);
    }

    public async Task<DownloadFile?> DownloadAsync(Guid id, CancellationToken ct)
    {
        var file = await repository.GetAsync(id, ct);
        return file is null ? null : new DownloadFile(storage.OpenRead(file.StorageKey),
            file.OriginalName, file.ContentType ?? "application/octet-stream");
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
    {
        var file = await repository.GetAsync(id, ct);
        if (file is null) return false;
        await repository.DeleteAsync(file, ct);
        storage.Delete(file.StorageKey);
        return true;
    }
}