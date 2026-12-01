namespace EnterpriseAIKnowledgeAssistant.Models;

public class VectorSearchResult
{
    public long Id { get; set; }

    public string Content { get; set; } = string.Empty;

    public string? SourceFile { get; set; }

    public double Similarity { get; set; }
}