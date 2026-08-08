using RagServiceApi.Models;

namespace RagServiceApi.Embedding;

public class DocumentEmbeddingService
{
    private readonly OnnxEmbeddingService _embeddingService;

    public DocumentEmbeddingService(OnnxEmbeddingService embeddingService)
    {
        _embeddingService = embeddingService;
    }

    public List<DocumentChunk> GenerateEmbeddings(List<DocumentChunk> chunks)
    {
        foreach (var chunk in chunks)
        {
            chunk.Embedding = _embeddingService.CreateEmbedding(
                $"passage: {chunk.Text}");
        }

        return chunks;
    }
}