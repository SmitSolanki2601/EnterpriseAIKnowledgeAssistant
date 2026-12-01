namespace EnterpriseAIKnowledgeAssistant.Services
{
    public interface IAIService
    {
        Task<string> AskAsync(string question);
        Task<string> AskWithContextAsync(
        string question,
        string context);
    }
}
