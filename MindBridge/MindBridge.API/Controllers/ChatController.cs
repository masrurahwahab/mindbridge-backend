using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MindBridge.API.Data;
using MindBridge.API.Models;
using MindBridge.API.Models.DTOs;
using MindBridge.API.Services;

namespace MindBridge.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ChatController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly OpenAIService _openAI;
    private readonly DistressDetectionService _distress;

    public ChatController(AppDbContext db, OpenAIService openAI, DistressDetectionService distress)
    {
        _db = db;
        _openAI = openAI;
        _distress = distress;
    }

    [HttpPost("send")]
    public async Task<ActionResult<ChatResponse>> SendMessage(ChatRequest request)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // Check for distress
        var isDistress = _distress.DetectDistress(request.Message);
        string response;

        if (isDistress)
        {
            response = DistressDetectionService.SafetyResponse;
        }
        else
        {
            // Get recent history for context
            var history = await _db.ChatMessages
                .Where(m => m.UserId == userId)
                .OrderByDescending(m => m.Timestamp)
                .Take(5)
                .OrderBy(m => m.Timestamp)
                .Select(m => new { m.Message, m.Response })
                .ToListAsync();

            var chatHistory = new List<(string role, string content)>();
            foreach (var h in history)
            {
                chatHistory.Add(("user", h.Message));
                chatHistory.Add(("assistant", h.Response));
            }

            response = await _openAI.GetChatResponseAsync(request.Message, chatHistory);
        }

        // Save to database
        var chatMessage = new ChatMessage
        {
            UserId = userId,
            Message = request.Message,
            Response = response,
            IsDistress = isDistress
        };

        _db.ChatMessages.Add(chatMessage);
        await _db.SaveChangesAsync();

        return Ok(new ChatResponse
        {
            Id = chatMessage.Id,
            Message = chatMessage.Message,
            Response = chatMessage.Response,
            IsDistress = chatMessage.IsDistress,
            Timestamp = chatMessage.Timestamp
        });
    }

    [HttpGet("history")]
    public async Task<ActionResult<List<ChatResponse>>> GetHistory([FromQuery] int limit = 50)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var messages = await _db.ChatMessages
            .Where(m => m.UserId == userId)
            .OrderByDescending(m => m.Timestamp)
            .Take(limit)
            .OrderBy(m => m.Timestamp)
            .Select(m => new ChatResponse
            {
                Id = m.Id,
                Message = m.Message,
                Response = m.Response,
                IsDistress = m.IsDistress,
                Timestamp = m.Timestamp
            })
            .ToListAsync();

        return Ok(messages);
    }
}