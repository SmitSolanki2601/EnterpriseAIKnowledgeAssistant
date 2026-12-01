namespace EnterpriseAIKnowledgeAssistant.Models
{
    public class DocumentChunk
    {
        public int Id { get; set; }

        public string Content { get; set; } = string.Empty;

        public List<float> Embedding { get; set; } = new();
    }
}
