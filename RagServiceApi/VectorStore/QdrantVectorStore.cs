using Qdrant.Client;
using Qdrant.Client.Grpc;
using RagServiceApi.Models;

namespace RagServiceApi.VectorStore;

public class QdrantVectorStore : IVectorStore
{
    private readonly QdrantClient _client;
    private readonly QdrantOptions _options;

    public QdrantVectorStore(
        QdrantClient client,
        QdrantOptions options)
    {
        _client = client;
        _options = options;
    }

    public async Task InitializeAsync()
    {
        var exists = await _client.CollectionExistsAsync(_options.CollectionName);
        if (exists)
            return;

        await _client.CreateCollectionAsync(
            collectionName: _options.CollectionName,
            vectorsConfig: new VectorParams
            {
                Size = (ulong)_options.VectorSize,
                Distance = Distance.Cosine
            });

        Console.WriteLine("Qdrant collection created.");
    }


    private PointStruct ToPoint(DocumentChunk chunk)
    {
        return new PointStruct
        {
            Id = new PointId
            {
                Uuid = chunk.Id.ToString()
            },

            Vectors = chunk.Embedding,

            Payload =
        {
            ["DocumentName"] = chunk.DocumentName,
            ["Order"] = chunk.Order,
            ["StartParagraph"] = chunk.StartParagraph,
            ["EndParagraph"] = chunk.EndParagraph,
            ["Text"] = chunk.Text
        }
        };
    }

    public async Task UpsertAsync(IEnumerable<DocumentChunk> chunks)
    {
        var points = chunks.Select(ToPoint).ToList();

        await _client.UpsertAsync(
            collectionName: _options.CollectionName,
            points: points);
    }


    private static DocumentChunk ToDocumentChunk(ScoredPoint point)
    {
        var payload = point.Payload;

        return new DocumentChunk
        {
            Id = Guid.Parse(point.Id.Uuid),

            DocumentName = payload["DocumentName"].StringValue,

            Order = (int)payload["Order"].IntegerValue,

            StartParagraph = (int)payload["StartParagraph"].IntegerValue,

            EndParagraph = (int)payload["EndParagraph"].IntegerValue,

            Text = payload["Text"].StringValue
        };
    }

    public async Task<IReadOnlyList<SearchResult>> SearchAsync(float[] embedding, int top = 5)
    {
        var result = await _client.SearchAsync(
            collectionName: _options.CollectionName,
            vector: embedding,
            limit: (ulong)top);

        return result
            .Select(x => new SearchResult
            {
                Chunk = ToDocumentChunk(x),
                Score = x.Score
            })
            .ToList();
    }


    public async Task DeleteDocumentAsync(string documentName)
    {
        await _client.DeleteAsync(
            collectionName: _options.CollectionName,
            filter: new Filter
            {
                Must =
                {
                new Condition
                {
                    Field = new FieldCondition
                    {
                        Key = "DocumentName",
                        Match = new Match
                        {
                            Keyword = documentName
                        }
                    }
                }
                }
            });
    }
}