using EnterpriseAIKnowledgeAssistant.Models;

namespace EnterpriseAIKnowledgeAssistant.Services;

public class InMemoryVectorStore
{
    private List<DocumentChunk> _chunks = new();

    public void Save(List<DocumentChunk> chunks)
    {
        _chunks = chunks;
    }

    public List<DocumentChunk> GetAll()
    {
        return _chunks;
    }
}
