using Qdrant.Client;
using RagServiceApi.Chunking;
using RagServiceApi.Embedding;
using RagServiceApi.Models;
using RagServiceApi.Readers;
using RagServiceApi.Services;
using RagServiceApi.VectorStore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
// builder.Services.AddOpenApi();

builder.Services.AddSingleton(new DocumentOptions
{
    DocumentsPath = Path.Combine(builder.Environment.ContentRootPath, "Documents")
});

builder.Services.AddSingleton(new EmbeddingOptions
{
    ModelPath = Path.Combine(
        builder.Environment.ContentRootPath,
        "AIModels",
        "MultilingualE5Small",
        "model.onnx"
    ),

    TokenizerPath = Path.Combine(
        builder.Environment.ContentRootPath,
        "AIModels",
        "MultilingualE5Small",
        "tokenizer.json"
    )
});

builder.Services.AddSingleton<HuggingFaceTokenizer>(sp =>
{
    var options = sp.GetRequiredService<EmbeddingOptions>();

    return new HuggingFaceTokenizer(options.TokenizerPath);
});

builder.Services.AddSingleton<OnnxEmbeddingService>();

builder.Services.AddSingleton<DocumentEmbeddingService>();

builder.Services.AddSingleton<WordDocumentReader>();

builder.Services.AddSingleton<TextChunker>();

builder.Services.AddSingleton(new QdrantOptions
{
    Host = "localhost",
    Port = 6334,
    CollectionName = "documents",
    VectorSize = 384
});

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

var app = builder.Build();

////////
var indexer = app.Services.GetRequiredService<DocumentIndexer>();

await indexer.IndexAsync("Manual.docx");

Console.WriteLine("Document indexed successfully.");

var searchService = app.Services.GetRequiredService<SearchService>();

var results = await searchService.SearchAsync(
    "چگونه تنظیمات دستگاه را درست کنم؟");

Console.WriteLine();
Console.WriteLine("===== SEARCH RESULTS =====");

var promptBuilder =
    app.Services.GetRequiredService<PromptBuilder>();

var prompt = promptBuilder.Build(
    "چگونه کاربر جدید ایجاد کنم؟",
    results);

File.WriteAllText("prompt.txt", prompt);
/////////
// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi();
//}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
