using EnterpriseAIKnowledgeAssistant.Models;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseAIKnowledgeAssistant.Data;

public class KnowledgeDbContext : DbContext
{
    public KnowledgeDbContext(
        DbContextOptions<KnowledgeDbContext> options)
        : base(options)
    {
    }

    public DbSet<DocumentChunkEntity> DocumentChunks =>
        Set<DocumentChunkEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasPostgresExtension("vector");

        modelBuilder.Entity<DocumentChunkEntity>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd();
    }
}