using RagServiceApi.Models;

namespace RagServiceApi.VectorStore;

public interface IVectorStore
{
    Task InitializeAsync();

    Task UpsertAsync(IEnumerable<DocumentChunk> chunks);

    Task<IReadOnlyList<SearchResult>> SearchAsync(float[] embedding, int top = 5);

    Task DeleteDocumentAsync(string documentName);
}