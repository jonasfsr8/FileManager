namespace FileManager.Application.Dtos;

public sealed record JobDto(Guid Id, Guid FileId, string JobType, int Status,
    DateTime CreatedAt, DateTime? CompletedAt, int Attempts, string? ErrorMessage);