using EnterpriseAIKnowledgeAssistant.Models;

namespace EnterpriseAIKnowledgeAssistant.Services;

public interface IVectorStore
{
    Task SaveAsync(
        IEnumerable<DocumentChunk> chunks,
        string sourceFile);

    Task<List<VectorSearchResult>> SearchAsync(
        List<float> queryEmbedding,
        int topK);
}