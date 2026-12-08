namespace CoachPulseAI.Services;

public class AiAgentReply
{
    public string Answer { get; set; } = string.Empty;
    public string ModeUsed { get; set; } = "Local DB Engine";
}

public interface ICoachingAiAgentService
{
    Task<AiAgentReply> AskAsync(string userQuery, string userEmail, string userRole);
}
