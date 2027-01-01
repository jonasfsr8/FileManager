using FileManager.Application.Dtos;

namespace FileManager.Application.Interfaces
{
    public interface IFileService
    {
        Task<IReadOnlyList<FileDto>> ListAsync(CancellationToken ct);
        Task<FileDto?> GetAsync(Guid id, CancellationToken ct);
        Task<FileDto> UploadAsync(string name, string? contentType, long size, Stream content, CancellationToken ct);
        Task<DownloadFile?> DownloadAsync(Guid id, CancellationToken ct);
        Task<bool> DeleteAsync(Guid id, CancellationToken ct);
    }
}
