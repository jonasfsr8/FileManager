namespace FileManager.Application.Dtos
{
    public sealed record DownloadFile(Stream Content, string Name, string ContentType);
}
