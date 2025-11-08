using Microsoft.AspNetCore.Mvc;
using CampusAR.Models;

namespace CampusAR.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ARNotesController : ControllerBase
{
    private static readonly List<ARNote> _notes = new();

    [HttpGet]
    public IActionResult GetNotes()
    {
        return Ok(_notes.OrderByDescending(n => n.CreatedAt));
    }

    [HttpGet("location/{locationId}")]
    public IActionResult GetNotesByLocation(int locationId)
    {
        var locationNotes = _notes.Where(n => n.LocationId == locationId)
                                 .OrderByDescending(n => n.CreatedAt)
                                 .ToList();
        return Ok(locationNotes);
    }

    [HttpPost]
    public IActionResult CreateNote(ARNote note)
    {
        note.Id = _notes.Count + 1;
        note.CreatedAt = DateTime.UtcNow;
        _notes.Add(note);
        return CreatedAtAction(nameof(GetNotes), note);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteNote(int id)
    {
        var note = _notes.FirstOrDefault(n => n.Id == id);
        if (note == null) return NotFound();

        _notes.Remove(note);
        return NoContent();
    }
}