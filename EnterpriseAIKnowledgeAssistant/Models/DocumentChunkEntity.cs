using System.ComponentModel.DataAnnotations.Schema;
using Pgvector;

namespace EnterpriseAIKnowledgeAssistant.Models;

[Table("document_chunks", Schema = "public")]
public class DocumentChunkEntity
{
    [Column("id")]
    public long Id { get; set; }

    [Column("content")]
    public string Content { get; set; } = string.Empty;

    [Column("source_file")]
    public string? SourceFile { get; set; }

    [Column("embedding", TypeName = "vector(768)")]
    public Vector Embedding { get; set; } = null!;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
}