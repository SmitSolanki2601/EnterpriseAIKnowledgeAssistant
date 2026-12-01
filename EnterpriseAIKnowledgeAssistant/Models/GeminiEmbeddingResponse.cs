namespace EnterpriseAIKnowledgeAssistant.Models
{
    public class GeminiEmbeddingResponse
    {
        public GeminiEmbedding? Embedding { get; set; }
    }

    public class GeminiEmbedding
    {
        public List<float> Values { get; set; } = new();
    }
}
