namespace FileManager.Domain.Entities;

public sealed class FileRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string OriginalName { get; set; } = "";
    public string StorageKey { get; set; } = "";
    public string? ContentType { get; set; }
    public long SizeBytes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int Status { get; set; }
    public string? Sha256 { get; set; }
}