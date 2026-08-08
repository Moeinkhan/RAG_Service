using RagServiceApi.Models;
using System.Text;

namespace RagServiceApi.Chunking;

public class TextChunker2
{
    // فعلاً هر Chunk حداکثر شامل 5 پاراگراف است
    private const int ParagraphsPerChunk = 5;

    // هر Chunk با 1 پاراگراف از Chunk قبلی همپوشانی دارد
    private const int Overlap = 1;

    public List<DocumentChunk> CreateChunks(Document document)
    {
        var chunks = new List<DocumentChunk>();

        int order = 0;

        for (int i = 0; i < document.Paragraphs.Count; i += ParagraphsPerChunk - Overlap)
        {
            var builder = new StringBuilder();

            int end = Math.Min(i + ParagraphsPerChunk, document.Paragraphs.Count);

            for (int j = i; j < end; j++)
            {
                builder.AppendLine(document.Paragraphs[j]);
            }

            chunks.Add(new DocumentChunk
            {
                Order = order++,
                Text = builder.ToString().Trim()
            });

            if (end == document.Paragraphs.Count)
                break;
        }

        return chunks;
    }
}