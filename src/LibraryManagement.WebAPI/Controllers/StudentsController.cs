using LibraryManagement.Application.DTOs;
using LibraryManagement.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.WebApi.Controllers;

public class StudentsController : BaseController
{
    private readonly IBaseService<StudentDto> _service;

    public StudentsController(IBaseService<StudentDto> service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StudentDto>>> List(CancellationToken ct)
        => Ok(await _service.List(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudentDto>> FindById(int id, CancellationToken ct)
    {
        var dto = await _service.FindById(id, ct);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create([FromBody] StudentDto dto, CancellationToken ct)
    {
        var id = await _service.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(FindById), new { id }, id);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] StudentDto dto, CancellationToken ct)
    {
        await _service.UpdateAsync(id, dto, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return NoContent();
    }
}


