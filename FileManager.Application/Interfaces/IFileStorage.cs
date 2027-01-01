namespace FileManager.Application.Interfaces
{
    public interface IFileStorage
    {
        Task SaveAsync(string key, Stream content, CancellationToken ct);
        Stream OpenRead(string key);
        void Delete(string key);
    }
}
