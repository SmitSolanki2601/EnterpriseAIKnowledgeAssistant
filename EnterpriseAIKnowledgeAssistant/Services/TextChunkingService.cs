using System.Text;

namespace EnterpriseAIKnowledgeAssistant.Services
{
    public class TextChunkingService : ITextChunkingService
    {
        public List<string> CreateChunks(
            string text,
            int chunkSize,
            int overlap)
        {
            var chunks = new List<string>();

            if (string.IsNullOrWhiteSpace(text))
                return chunks;

            if (chunkSize <= 0)
                throw new ArgumentException(
                    "Chunk size must be greater than zero.");

            if (overlap < 0 || overlap >= chunkSize)
                throw new ArgumentException(
                    "Overlap must be smaller than chunk size.");

            int startIndex = 0;

            while (startIndex < text.Length)
            {
                int length = Math.Min(
                    chunkSize,
                    text.Length - startIndex);

                string chunk = text
                    .Substring(startIndex, length)
                    .Trim();

                if (!string.IsNullOrWhiteSpace(chunk))
                {
                    chunks.Add(chunk);
                }

                if (startIndex + length >= text.Length)
                    break;

                startIndex += chunkSize - overlap;
            }

            return chunks;
        }

        public List<string> CreateChunksByParagraph(
    string text,
    int chunkSize,
    int overlap)
        {
            var chunks = new List<string>();

            if (string.IsNullOrWhiteSpace(text))
                return chunks;

            var paragraphs = text.Split(
                new[] { "\r\n\r\n", "\n\n" },
                StringSplitOptions.RemoveEmptyEntries);

            var currentChunk = new StringBuilder();

            foreach (var paragraph in paragraphs)
            {
                var cleanParagraph = paragraph.Trim();

                if (currentChunk.Length + cleanParagraph.Length > chunkSize &&
                    currentChunk.Length > 0)
                {
                    chunks.Add(currentChunk.ToString().Trim());
                    currentChunk.Clear();
                }

                currentChunk.AppendLine(cleanParagraph);
            }

            if (currentChunk.Length > 0)
            {
                chunks.Add(currentChunk.ToString().Trim());
            }

            return chunks;
        }
    }
}
