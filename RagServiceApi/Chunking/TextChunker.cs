using System.Text;
using RagServiceApi.Models;

namespace RagServiceApi.Chunking;

public class TextChunker
{
    // فعلاً بر اساس کاراکتر کار می‌کنیم
    // بعداً به Token تغییرش می‌دهیم.
    private const int MaxChunkLength = 1200;

    // دو پاراگراف همپوشانی
    private const int OverlapParagraphs = 2;

    public List<DocumentChunk> CreateChunks(Document document)
    {
        var chunks = new List<DocumentChunk>();

        int chunkOrder = 0;
        int startParagraph = 0;

        while (startParagraph < document.Paragraphs.Count)
        {
            var builder = new StringBuilder();

            int endParagraph = startParagraph;

            while (endParagraph < document.Paragraphs.Count)
            {
                var paragraph = document.Paragraphs[endParagraph];

                // اگر اضافه کردن این پاراگراف باعث بزرگ شدن Chunk شود
                if (builder.Length > 0 &&
                    builder.Length + paragraph.Length > MaxChunkLength)
                {
                    break;
                }

                builder.AppendLine(paragraph);

                endParagraph++;
            }

            chunks.Add(new DocumentChunk
            {
                Order = chunkOrder++,
                DocumentName = document.Name,
                StartParagraph = startParagraph,
                EndParagraph = endParagraph - 1,
                Text = builder.ToString().Trim()
            });

            // اگر به انتهای سند رسیدیم، تمام
            if (endParagraph >= document.Paragraphs.Count)
                break;

            // شروع Chunk بعدی با همپوشانی
            startParagraph = Math.Max(0, endParagraph - OverlapParagraphs);
        }

        return chunks;
    }
}