using System.ComponentModel.DataAnnotations;

namespace CoachPulseAI.Models;

public class AppUser
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(120)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string Role { get; set; } = "Staff"; // Admin, Staff, Teacher

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
