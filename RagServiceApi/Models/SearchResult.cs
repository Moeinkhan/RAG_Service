namespace RagServiceApi.Models;

public class SearchResult
{
    public required DocumentChunk Chunk { get; init; }
    public float Score { get; init; }
}