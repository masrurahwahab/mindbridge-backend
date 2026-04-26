using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MindBridge.API.Data;
using MindBridge.API.Models;
using MindBridge.API.Models.DTOs;

namespace MindBridge.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MoodController : ControllerBase
{
    private readonly AppDbContext _db;

    public MoodController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    public async Task<ActionResult<MoodResponse>> LogMood(MoodRequest request)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var entry = new MoodEntry
        {
            UserId = userId,
            Mood = request.Mood,
            Label = request.Label,
            Emoji = request.Emoji,
            Note = request.Note
        };

        _db.MoodEntries.Add(entry);
        await _db.SaveChangesAsync();

        return Ok(new MoodResponse
        {
            Id = entry.Id,
            Mood = entry.Mood,
            Label = entry.Label,
            Emoji = entry.Emoji,
            Note = entry.Note,
            Date = entry.Date
        });
    }

    [HttpGet]
    public async Task<ActionResult<List<MoodResponse>>> GetMoods([FromQuery] int days = 30)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var since = DateTime.UtcNow.AddDays(-days);

        var moods = await _db.MoodEntries
            .Where(m => m.UserId == userId && m.Date >= since)
            .OrderByDescending(m => m.Date)
            .Select(m => new MoodResponse
            {
                Id = m.Id,
                Mood = m.Mood,
                Label = m.Label,
                Emoji = m.Emoji,
                Note = m.Note,
                Date = m.Date
            })
            .ToListAsync();

        return Ok(moods);
    }

    [HttpGet("stats")]
    public async Task<ActionResult> GetStats()
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var moods = await _db.MoodEntries
            .Where(m => m.UserId == userId)
            .ToListAsync();

        if (!moods.Any())
            return Ok(new { average = 0, total = 0, streak = 0 });

        var average = Math.Round(moods.Average(m => m.Mood), 1);
        var total = moods.Count;

        // Calculate streak
        var streak = 0;
        var today = DateTime.UtcNow.Date;
        for (int i = 0; i < 365; i++)
        {
            var checkDate = today.AddDays(-i);
            if (moods.Any(m => m.Date.Date == checkDate))
                streak++;
            else
                break;
        }

        return Ok(new { average, total, streak });
    }
}