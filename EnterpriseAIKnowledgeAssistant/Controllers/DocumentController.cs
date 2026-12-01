using EnterpriseAIKnowledgeAssistant.Data;
using EnterpriseAIKnowledgeAssistant.Models;
using EnterpriseAIKnowledgeAssistant.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EnterpriseAIKnowledgeAssistant.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentController : ControllerBase
    {
        private readonly IWebHostEnvironment _environment;
        private readonly ITextChunkingService _chunkingService;
        private readonly IEmbeddingService _embeddingService;
        private readonly IAIService _aiService;
        private readonly KnowledgeDbContext _dbContext;
        private readonly IVectorStore _persistentVectorStore;
        public DocumentController(
            IWebHostEnvironment environment,
            ITextChunkingService chunkingService,
            IEmbeddingService embeddingService,
            IAIService aiService,
             KnowledgeDbContext dbContext,
             IVectorStore persistentVectorStore)
        {
            _environment = environment;
            _chunkingService = chunkingService;
            _embeddingService = embeddingService;
            _aiService = aiService;
            _dbContext = dbContext;
            _persistentVectorStore = persistentVectorStore;
        }

        [HttpPost("process-mock")]
        public async Task<IActionResult> ProcessMockDocument()
        {
            var filePath = Path.Combine(
                _environment.ContentRootPath,
                "Data",
                "mock.txt");
            if (!System.IO.File.Exists(filePath))
            {
                return NotFound(
                    $"File not found: {filePath}");
            }

            var text =
                await System.IO.File.ReadAllTextAsync(filePath);
            var documentChunks = new List<DocumentChunk>();
            int id = 1;

            var chunks =
                _chunkingService.CreateChunksByParagraph(
                    text,
                    chunkSize: 150,
                    overlap: 30);

            var results = new List<object>();

            foreach (var chunk in chunks)
            {
                var embedding =
                    await _embeddingService
                        .GenerateEmbeddingAsync(chunk);

                documentChunks.Add(new DocumentChunk
                {
                    Id = id++,
                    Content = chunk,
                    Embedding = embedding
                });
            }
            // In memory store            _vectorStore.Save(documentChunks);
                       
            await _persistentVectorStore.SaveAsync(
                documentChunks,
                "mock.txt");
            return Ok(documentChunks.Select(x => new
            {
                x.Id,
                x.Content,
                VectorLength = x.Embedding.Count,
                VectorPreview = x.Embedding.Take(10)
            }));
        }


        [HttpPost("search")]
        public async Task<IActionResult> Search(
    [FromBody] string question)
        {
            var questionEmbedding =
                await _embeddingService
                    .GenerateEmbeddingAsync(question);

            var results =
                await _persistentVectorStore
                    .SearchAsync(
                        questionEmbedding,
                        topK: 3);

            return Ok(results);
        }

        [HttpPost("ask")]
        public async Task<IActionResult> AskDocument(
    [FromBody] string question)
        {
            if (string.IsNullOrWhiteSpace(question))
            {
                return BadRequest("Question is required.");
            }

            // 1. Generate embedding for the question
            var questionEmbedding =
                await _embeddingService
                    .GenerateEmbeddingAsync(question);

            // 2. Retrieve relevant chunks from Supabase
            var relevantChunks =
                await _vectorStore.SearchAsync(
                    questionEmbedding,
                    topK: 2);

            if (!relevantChunks.Any())
            {
                return BadRequest(
                    "No relevant document content was found.");
            }

            // 3. Build context
            var context = string.Join(
                "\n\n",
                relevantChunks.Select((x, index) =>
                    $"""
            [Source {index + 1}]
            File: {x.SourceFile}

            {x.Content}
            """));

            // 4. Ask Gemini using retrieved context
            var answer =
                await _aiService.AskWithContextAsync(
                    question,
                    context);

            return Ok(new
            {
                Question = question,
                Answer = answer,
                Sources = relevantChunks
            });
        }

        [HttpPost("search2")]
        public async Task<IActionResult> Search2(
    [FromBody] string question)
        {
            var questionEmbedding =
                await _embeddingService
                    .GenerateEmbeddingAsync(question);

            var storedChunks =
                _vectorStore.GetAll();

            if (!storedChunks.Any())
            {
                return BadRequest(
                    "No document embeddings found. Run process-mock first.");
            }

            var results = storedChunks
                .Select(chunk => new
                {
                    chunk.Id,
                    chunk.Content,

                    Similarity = CosineSimilarity(
                        questionEmbedding,
                        chunk.Embedding)
                })
                .OrderByDescending(x => x.Similarity)
                .Take(3)
                .ToList();

            return Ok(results);


        }

        [HttpPost("ask")]
        public async Task<IActionResult> AskDocument(
    [FromBody] string question)
        {
            if (string.IsNullOrWhiteSpace(question))
            {
                return BadRequest("Question is required.");
            }

            var storedChunks =
                _vectorStore.GetAll();

            if (!storedChunks.Any())
            {
                return BadRequest(
                    "No document embeddings found. Run process-mock first.");
            }

            // STEP 1:
            // Convert the user's question into an embedding.
            var questionEmbedding =
                await _embeddingService
                    .GenerateEmbeddingAsync(question);

            // STEP 2: 
            // Compare question embedding with stored document embeddings. Top-K retrieval - K = 2  .Take(2)
            var relevantChunks = storedChunks
                .Select(chunk => new
                {
                    Chunk = chunk,

                    Similarity = CosineSimilarity(
                        questionEmbedding,
                        chunk.Embedding)
                })
                .OrderByDescending(x => x.Similarity)
                .Take(2)
                .ToList();

            // STEP 3:
            // Combine retrieved chunks into context.
            var context = string.Join(
                "\n\n",
                relevantChunks.Select((x, index) =>
                    $"""
            [Chunk {index + 1}]
            {x.Chunk.Content}
            """));

            // STEP 4:
            // Send question + retrieved context to Gemini.
            var answer =
                await _aiService.AskWithContextAsync(
                    question,
                    context);

            // STEP 5:
            // Return answer + retrieved sources.
            return Ok(new
            {
                Question = question,

                Answer = answer,

                Sources = relevantChunks.Select(x => new
                {
                    x.Chunk.Id,
                    x.Chunk.Content,
                    x.Similarity
                })
            });
        }

        [HttpGet("db-test")]
        public async Task<IActionResult> TestDatabase()
        {
            var canConnect =
                await _dbContext.Database.CanConnectAsync();

            return Ok(new
            {
                Connected = canConnect
            });
        }
        #region Private methods
        private static double CosineSimilarity(
    List<float> vectorA,
    List<float> vectorB)
        {
            if (vectorA.Count != vectorB.Count)
            {
                throw new ArgumentException(
                    "Vectors must have the same dimensions.");
            }

            double dotProduct = 0;
            double magnitudeA = 0;
            double magnitudeB = 0;

            for (int i = 0; i < vectorA.Count; i++)
            {
                dotProduct += vectorA[i] * vectorB[i];

                magnitudeA +=
                    vectorA[i] * vectorA[i];

                magnitudeB +=
                    vectorB[i] * vectorB[i];
            }

            magnitudeA = Math.Sqrt(magnitudeA);
            magnitudeB = Math.Sqrt(magnitudeB);

            if (magnitudeA == 0 || magnitudeB == 0)
                return 0;

            return dotProduct /
                   (magnitudeA * magnitudeB);
        }

        #endregion
    }
}
