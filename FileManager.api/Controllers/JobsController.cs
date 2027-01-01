using FileManager.Application.Dtos;
using FileManager.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FileManager.Api.Controllers;

[ApiController]
public sealed class JobsController(IJobService service) : ControllerBase
{
    [HttpGet("jobs")]
    public async Task<ActionResult<IReadOnlyList<JobDto>>> List(CancellationToken ct) =>
        Ok(await service.ListAsync(null, ct));

    [HttpGet("jobs/{id:guid}")]
    public async Task<ActionResult<JobDto>> Get(Guid id, CancellationToken ct)
    {
        var job = await service.GetAsync(id, ct);
        return job is null ? NotFound() : Ok(job);
    }

    [HttpGet("files/{id:guid}/jobs")]
    public async Task<ActionResult<IReadOnlyList<JobDto>>> ListForFile(Guid id, CancellationToken ct) =>
        Ok(await service.ListAsync(id, ct));
}