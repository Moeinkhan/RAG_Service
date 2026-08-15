using Qdrant.Client;
using RagServiceApi.Chunking;
using RagServiceApi.Embedding;
using RagServiceApi.Models;
using RagServiceApi.Readers;
using RagServiceApi.Services;
using RagServiceApi.VectorStore;

var builder = WebApplication.CreateBuilder(args);

// Configurations
var ragConfiguration = builder.Configuration.GetSection("Rag");

builder.Services.AddSingleton(new DocumentOptions
{
    DocumentsPath = Path.Combine(
        builder.Environment.ContentRootPath,
        ragConfiguration["Documents:Path"]!)
});

builder.Services.AddSingleton(new EmbeddingOptions
{
    ModelPath = Path.Combine(
        builder.Environment.ContentRootPath,
        ragConfiguration["Embedding:ModelPath"]!),

    TokenizerPath = Path.Combine(
        builder.Environment.ContentRootPath,
        ragConfiguration["Embedding:TokenizerPath"]!)
});

builder.Services.AddSingleton(new QdrantOptions
{
    Host = ragConfiguration["Qdrant:Host"]!,
    Port = int.Parse(ragConfiguration["Qdrant:Port"]!),
    CollectionName = ragConfiguration["Qdrant:CollectionName"]!,
    VectorSize = int.Parse(ragConfiguration["Qdrant:VectorSize"]!)
});

builder.Services.AddSingleton(new LLMOptions
{
    ModelPath = Path.Combine(
        builder.Environment.ContentRootPath,
        ragConfiguration["LLM:ModelPath"]!)
});


// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<HuggingFaceTokenizer>(sp =>
{
    var options = sp.GetRequiredService<EmbeddingOptions>();

    return new HuggingFaceTokenizer(options.TokenizerPath);
});

builder.Services.AddSingleton<OnnxEmbeddingService>();

builder.Services.AddSingleton<DocumentEmbeddingService>();

builder.Services.AddSingleton<WordDocumentReader>();

builder.Services.AddSingleton<TextChunker>();

builder.Services.AddSingleton(sp =>
{
    var options = sp.GetRequiredService<QdrantOptions>();

    return new QdrantClient(
        host: options.Host,
        port: options.Port);
});

builder.Services.AddSingleton<IVectorStore, QdrantVectorStore>();

builder.Services.AddSingleton<DocumentIndexer>();

builder.Services.AddSingleton<SearchService>();

builder.Services.AddSingleton<PromptBuilder>();

builder.Services.AddSingleton<LLMService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var vectorStore = scope.ServiceProvider
        .GetRequiredService<IVectorStore>();

    await vectorStore.InitializeAsync();
}

app.Run();
