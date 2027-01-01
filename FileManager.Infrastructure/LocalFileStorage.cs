using FileManager.Application.Interfaces;

namespace FileManager.Infrastructure;

public sealed class LocalFileStorage : IFileStorage
{
    private readonly string root;

    public LocalFileStorage(string root)
    {
        this.root = Path.GetFullPath(root);
        Directory.CreateDirectory(this.root);
    }

    private string Resolve(string key)
    {
        if (string.IsNullOrWhiteSpace(key) || key != Path.GetFileName(key) || key.Contains('\\') || key.Contains('/'))
            throw new ArgumentException("Chave de armazenamento inválida.", nameof(key));
        return Path.Combine(root, key);
    }

    public async Task SaveAsync(string key, Stream content, CancellationToken ct)
    {
        var path = Resolve(key);
        await using var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, true);
        try { await content.CopyToAsync(output, ct); }
        catch
        {
            await output.DisposeAsync();
            File.Delete(path);
            throw;
        }
    }

    public Stream OpenRead(string key) => File.OpenRead(Resolve(key));

    public void Delete(string key) => File.Delete(Resolve(key));
}