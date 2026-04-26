using System.ComponentModel.DataAnnotations;

namespace MindBridge.API.Models.DTOs;

public class ChatRequest
{
    [Required]
    [MaxLength(2000)]
    public string Message { get; set; } = string.Empty;
}

public class ChatResponse
{
    public Guid Id { get; set; }
    public string Message { get; set; } = string.Empty;
    public string Response { get; set; } = string.Empty;
    public bool IsDistress { get; set; }
    public DateTime Timestamp { get; set; }
}