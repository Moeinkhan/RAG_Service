using RagServiceApi.Embedding;
using RagServiceApi.Models;
using RagServiceApi.VectorStore;

namespace RagServiceApi.Services;

public class SearchService
{
    private readonly OnnxEmbeddingService _embeddingService;
    private readonly IVectorStore _vectorStore;

    public SearchService(
        OnnxEmbeddingService embeddingService,
        IVectorStore vectorStore)
    {
        _embeddingService = embeddingService;
        _vectorStore = vectorStore;
    }

    public async Task<IReadOnlyList<SearchResult>> SearchAsync(string question, int top = 5, float minScore = 0.70f)
    {
        var embedding = _embeddingService.CreateEmbedding($"query: {question}");

        var results = await _vectorStore.SearchAsync(embedding, top);

        return results.Where(x => x.Score >= minScore).ToList();
    }
}