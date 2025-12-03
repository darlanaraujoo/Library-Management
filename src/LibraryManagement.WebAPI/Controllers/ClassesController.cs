using LibraryManagement.Application.DTOs;
using LibraryManagement.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.WebApi.Controllers;

public class ClassesController(IBaseService<ClassDto> service) : BaseController
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ClassDto>>> List(CancellationToken ct)
        => Ok(await service.List(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClassDto>> FindById(int id, CancellationToken ct)
    {
        var dto = await service.FindById(id, ct);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create([FromBody] ClassDto dto, CancellationToken ct)
    {
        var id = await service.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(FindById), new { id }, id);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] ClassDto dto, CancellationToken ct)
    {
        await service.UpdateAsync(id, dto, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await service.DeleteAsync(id, ct);
        return NoContent();
    }
}


