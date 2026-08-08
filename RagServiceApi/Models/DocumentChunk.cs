namespace RagServiceApi.Models;

public class DocumentChunk
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string DocumentName { get; set; } = string.Empty;

    public int Order { get; set; }

    public int StartParagraph { get; set; }

    public int EndParagraph { get; set; }

    public string Text { get; set; } = string.Empty;

    public float[] Embedding { get; set; } = Array.Empty<float>();
}