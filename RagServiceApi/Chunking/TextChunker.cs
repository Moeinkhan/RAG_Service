using System.Text;
using RagServiceApi.Embedding;
using RagServiceApi.Models;

namespace RagServiceApi.Chunking;

public class TextChunker
{
    private const int MaxChunkTokens = 400;
    private const int OverlapParagraphs = 1;

    private readonly HuggingFaceTokenizer _tokenizer;

    public TextChunker(HuggingFaceTokenizer tokenizer)
    {
        _tokenizer = tokenizer;
    }

    public List<DocumentChunk> CreateChunks(Document document)
    {
        var chunks = new List<DocumentChunk>();

        int chunkOrder = 0;
        int startParagraph = 0;

        while (startParagraph < document.Paragraphs.Count)
        {
            var builder = new StringBuilder();
            int chunkTokenCount = 0;

            int endParagraph = startParagraph;

            while (endParagraph < document.Paragraphs.Count)
            {
                var paragraph = document.Paragraphs[endParagraph];

                int paragraphTokenCount =
                    _tokenizer.CountTokens(paragraph);

                // اگر پاراگراف به تنهایی بزرگ‌تر از حد Chunk است
                if (paragraphTokenCount > MaxChunkTokens)
                {
                    // اگر Chunk فعلی چیزی دارد، اول آن را ذخیره کن
                    if (builder.Length > 0)
                    {
                        chunks.Add(new DocumentChunk
                        {
                            Order = chunkOrder++,
                            DocumentName = document.Name,
                            StartParagraph = startParagraph,
                            EndParagraph = endParagraph - 1,
                            Text = builder.ToString().Trim()
                        });

                        break;
                    }

                    // فعلاً این حالت را بعداً کامل‌تر می‌کنیم
                    builder.AppendLine(paragraph);
                    endParagraph++;

                    chunks.Add(new DocumentChunk
                    {
                        Order = chunkOrder++,
                        DocumentName = document.Name,
                        StartParagraph = startParagraph,
                        EndParagraph = endParagraph - 1,
                        Text = builder.ToString().Trim()
                    });

                    break;
                }

                // اگر اضافه کردن پاراگراف باعث عبور از حد Token شود
                if (builder.Length > 0 &&
                    chunkTokenCount + paragraphTokenCount > MaxChunkTokens)
                {
                    break;
                }

                builder.AppendLine(paragraph);

                chunkTokenCount += paragraphTokenCount;
                endParagraph++;
            }

            // اگر Chunk در حالت عادی ساخته شده
            if (builder.Length > 0 &&
                endParagraph > startParagraph)
            {
                // در حالت پاراگراف بزرگ قبلاً اضافه شده
                bool alreadyAdded =
                    chunks.Count > 0 &&
                    chunks[^1].StartParagraph == startParagraph &&
                    chunks[^1].EndParagraph == endParagraph - 1;

                if (!alreadyAdded)
                {
                    chunks.Add(new DocumentChunk
                    {
                        Order = chunkOrder++,
                        DocumentName = document.Name,
                        StartParagraph = startParagraph,
                        EndParagraph = endParagraph - 1,
                        Text = builder.ToString().Trim()
                    });
                }
            }

            // اگر به انتهای سند رسیدیم
            if (endParagraph >= document.Paragraphs.Count)
                break;

            // شروع Chunk بعدی با یک پاراگراف overlap
            startParagraph = Math.Max(
                startParagraph + 1,
                endParagraph - OverlapParagraphs);
        }

        return chunks;
    }
}
