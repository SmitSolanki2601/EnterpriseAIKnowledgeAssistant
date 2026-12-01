namespace EnterpriseAIKnowledgeAssistant.Services
{
    public interface ITextChunkingService
    {
        List<string> CreateChunks(
            string text,
            int chunkSize,
            int overlap);

        List<string> CreateChunksByParagraph(
            string text,
            int chunkSize,
            int overlap);
    }
}
