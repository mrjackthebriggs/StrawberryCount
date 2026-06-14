using Microsoft.AspNetCore.Mvc;
using StrawberryCount.Services;
using StrawberryCount.Models;

namespace StrawberryCount.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VoteController : ControllerBase
{
    private readonly IVoteService _service;

    public VoteController(IVoteService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _service.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var Vote = await _service.GetByIdAsync(id);
        return Vote is null ? NotFound() : Ok(Vote);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Vote vote)
    {
        var created = await _service.CreateAsync(vote);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Vote vote)
    {
        return await _service.UpdateAsync(id, vote) ? NoContent() : NotFound();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        return await _service.DeleteAsync(id) ? NoContent() : NotFound();
    }
}