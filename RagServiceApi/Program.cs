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

builder.Services.AddSingleton(new LLMOptions
{
    ModelPath = Path.Combine(
        builder.Environment.ContentRootPath,
        "AIModels",
        "Qwen",
        "qwen2.5-3b-instruct-q4_k_m.gguf")
});

builder.Services.AddSingleton<ChatService>();

var app = builder.Build();

////////

var searchService = app.Services.GetRequiredService<SearchService>();

var results = await searchService.SearchAsync(
    "چگونه یک کاربر جدید بسازم؟");

Console.WriteLine();
Console.WriteLine("===== SEARCH RESULTS =====");

var promptBuilder =
    app.Services.GetRequiredService<PromptBuilder>();

var prompt = promptBuilder.Build(
    "چگونه یک کاربر جدید ایجاد کنم؟",
    results);

File.WriteAllText("prompt.txt", prompt);

var chatService =
    app.Services.GetRequiredService<ChatService>();

var response = await chatService.GenerateAsync(prompt);

File.WriteAllText("output.txt", response);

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
