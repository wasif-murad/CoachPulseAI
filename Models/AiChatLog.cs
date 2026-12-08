using System.ComponentModel.DataAnnotations;

namespace CoachPulseAI.Models;

public class AiChatLog
{
    public int Id { get; set; }

    [StringLength(120)]
    public string UserEmail { get; set; } = string.Empty;

    [StringLength(30)]
    public string UserRole { get; set; } = string.Empty;

    [Required]
    public string UserQuery { get; set; } = string.Empty;

    [Required]
    public string AiResponse { get; set; } = string.Empty;

    [StringLength(50)]
    public string ModeUsed { get; set; } = "Local DB Engine";

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
