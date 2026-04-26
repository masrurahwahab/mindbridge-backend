using System.ComponentModel.DataAnnotations;

namespace MindBridge.API.Models.DTOs;

public class MoodRequest
{
    [Required]
    [Range(1, 5)]
    public int Mood { get; set; }

    [MaxLength(50)]
    public string Label { get; set; } = string.Empty;

    [MaxLength(10)]
    public string Emoji { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Note { get; set; }
}

public class MoodResponse
{
    public Guid Id { get; set; }
    public int Mood { get; set; }
    public string Label { get; set; } = string.Empty;
    public string Emoji { get; set; } = string.Empty;
    public string? Note { get; set; }
    public DateTime Date { get; set; }
}