namespace EnterpriseAIKnowledgeAssistant.Services
{
    public interface IEmbeddingService
    {
        Task<List<float>> GenerateEmbeddingAsync(
            string text);
    }
}
