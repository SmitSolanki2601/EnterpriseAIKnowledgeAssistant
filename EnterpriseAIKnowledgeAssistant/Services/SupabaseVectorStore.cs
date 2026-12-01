using EnterpriseAIKnowledgeAssistant.Data;
using EnterpriseAIKnowledgeAssistant.Models;
using Microsoft.EntityFrameworkCore;
using Pgvector;
using Pgvector.EntityFrameworkCore;

namespace EnterpriseAIKnowledgeAssistant.Services
{
    public class SupabaseVectorStore : IVectorStore
    {
        private readonly KnowledgeDbContext _dbContext;
        public SupabaseVectorStore(KnowledgeDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task SaveAsync(
       IEnumerable<DocumentChunk> chunks,
       string sourceFile)
        {
            var existingChunks =
                await _dbContext.DocumentChunks
                    .Where(x => x.SourceFile == sourceFile)
                    .ToListAsync();

            if (existingChunks.Count > 0)
            {
                _dbContext.DocumentChunks.RemoveRange(existingChunks);
            }

            foreach (var chunk in chunks)
            {
                var entity = new DocumentChunkEntity
                {
                    Content = chunk.Content,
                    SourceFile = sourceFile,
                    Embedding = new Vector(chunk.Embedding.ToArray())
                };

                _dbContext.DocumentChunks.Add(entity);
            }

            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<VectorSearchResult>> SearchAsync(
           List<float> queryEmbedding,
           int topK)
        {
            var queryVector =
                new Vector(queryEmbedding.ToArray());

            var matches =
                await _dbContext.DocumentChunks
                    .AsNoTracking()
                    .Select(x => new
                    {
                        x.Id,
                        x.Content,
                        x.SourceFile,

                        Distance =
                            x.Embedding
                                .CosineDistance(queryVector)
                    })
                    .OrderBy(x => x.Distance)
                    .Take(topK)
                    .ToListAsync();

            return matches
                .Select(x => new VectorSearchResult
                {
                    Id = x.Id,
                    Content = x.Content,
                    SourceFile = x.SourceFile,

                    Similarity = 1 - x.Distance
                })
                .ToList();
        }
    }
}
