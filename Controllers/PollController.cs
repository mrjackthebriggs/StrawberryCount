using Microsoft.AspNetCore.Mvc;
using StrawberryCount.Services;
using StrawberryCount.Models;

namespace StrawberryCount.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PollController : ControllerBase
{
    private readonly IPollService _service;

    public PollController(IPollService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _service.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var Poll = await _service.GetByIdAsync(id);
        return Poll is null ? NotFound() : Ok(Poll);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Poll poll)
    {
        var created = await _service.CreateAsync(poll);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] Poll poll)
    {
        return await _service.UpdateAsync(id, poll) ? NoContent() : NotFound();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        return await _service.DeleteAsync(id) ? NoContent() : NotFound();
    }
}