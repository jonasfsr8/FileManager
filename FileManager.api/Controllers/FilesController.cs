using FileManager.Application.Dtos;
using FileManager.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FileManager.Api.Controllers;

[ApiController]
[Route("files")]
public sealed class FilesController(IFileService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<FileDto>>> List(CancellationToken ct) =>
        Ok(await service.ListAsync(ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<FileDto>> Get(Guid id, CancellationToken ct)
    {
        var file = await service.GetAsync(id, ct);
        return file is null ? NotFound() : Ok(file);
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<FileDto>> Upload(IFormFile file, CancellationToken ct)
    {
        if (file.Length == 0 || string.IsNullOrWhiteSpace(file.FileName))
            return BadRequest("Informe um arquivo não vazio.");
        var name = Path.GetFileName(file.FileName);
        if (name.Length > 255 || file.ContentType.Length > 150)
            return BadRequest("Nome ou tipo do arquivo excede o tamanho permitido.");
        await using var stream = file.OpenReadStream();
        var result = await service.UploadAsync(name, file.ContentType, file.Length, stream, ct);
        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }

    [HttpGet("{id:guid}/download")]
    public async Task<IActionResult> Download(Guid id, CancellationToken ct)
    {
        var file = await service.DownloadAsync(id, ct);
        return file is null ? NotFound() : File(file.Content, file.ContentType, file.Name);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct) =>
        await service.DeleteAsync(id, ct) ? NoContent() : NotFound();
}