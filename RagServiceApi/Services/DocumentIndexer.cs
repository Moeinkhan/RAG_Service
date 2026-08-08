using RagServiceApi.Chunking;
using RagServiceApi.Embedding;
using RagServiceApi.Models;
using RagServiceApi.Readers;
using RagServiceApi.VectorStore;

namespace RagServiceApi.Services;

public class DocumentIndexer
{
    private readonly WordDocumentReader _reader;
    private readonly DocumentOptions _documentOptions;
    private readonly TextChunker _chunker;
    private readonly DocumentEmbeddingService _embeddingService;
    private readonly IVectorStore _vectorStore;

    public DocumentIndexer(
        WordDocumentReader reader,
        DocumentOptions documentOptions,
        TextChunker chunker,
        DocumentEmbeddingService embeddingService,
        IVectorStore vectorStore)
    {
        _reader = reader;
        _documentOptions = documentOptions;
        _chunker = chunker;
        _embeddingService = embeddingService;
        _vectorStore = vectorStore;
    }

    public async Task IndexAsync(string fileName)
    {
        var filePath = Path.Combine(_documentOptions.DocumentsPath, fileName);

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Document '{fileName}' was not found.", filePath);
        }

        var document = _reader.Read(filePath);

        var chunks = _chunker.CreateChunks(document);

        _embeddingService.GenerateEmbeddings(chunks);

        await _vectorStore.DeleteDocumentAsync(fileName);

        await _vectorStore.UpsertAsync(chunks);
    }

    public async Task DeleteAsync(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            throw new ArgumentException(
                "File name is required.",
                nameof(fileName));
        }

        await _vectorStore.DeleteDocumentAsync(fileName);
    }
}