namespace FileManager.Application.Dtos
{
    public sealed record FileDto(Guid Id, string OriginalName, string? ContentType,
        long SizeBytes, DateTime CreatedAt, int Status, string? Sha256);
}
