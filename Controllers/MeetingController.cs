using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NaoEsquece.Api.Data;

using NaoEsquece_api.DTOs;
using NaoEsquece_api.Models;

namespace NaoEsquece.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MeetingsController : ControllerBase
{
    private readonly AppDbContext _context;

    public MeetingsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Meetings>>> GetAll()
    {
        var meetings = await _context.Meetings
            .OrderBy(m => m.StartAt)
            .ThenBy(m => m.CreatedAt)
            .ToListAsync();

        return Ok(meetings);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Meetings>> GetById(Guid id)
    {
        var meeting = await _context.Meetings.FindAsync(id);

        if (meeting is null)
            return NotFound();

        return Ok(meeting);
    }

    [HttpPost]
    public async Task<ActionResult<Meetings>> Create([FromBody] CreateMeetingDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            return BadRequest("Title is required.");

        var meeting = new Meetings
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            StartAt = dto.StartAt,
            EndAt = dto.EndAt,
            Link = dto.Link,
            SourceText = dto.SourceText,
            CreatedAt = DateTime.UtcNow
        };

        _context.Meetings.Add(meeting);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = meeting.Id }, meeting);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateMeetingDto dto)
    {
        var meeting = await _context.Meetings.FindAsync(id);

        if (meeting is null)
            return NotFound();

        if (string.IsNullOrWhiteSpace(dto.Title))
            return BadRequest("Title is required.");

        meeting.Title = dto.Title;
        meeting.StartAt = dto.StartAt;
        meeting.EndAt = dto.EndAt;
        meeting.Link = dto.Link;
        meeting.SourceText = dto.SourceText;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var meeting = await _context.Meetings.FindAsync(id);

        if (meeting is null)
            return NotFound();

        _context.Meetings.Remove(meeting);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}