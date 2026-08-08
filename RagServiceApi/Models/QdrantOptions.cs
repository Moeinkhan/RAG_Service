namespace RagServiceApi.Models;

public class QdrantOptions
{
    public string Host { get; set; } = "localhost";

    public int Port { get; set; } = 6334;

    public string CollectionName { get; set; } = "documents";

    public int VectorSize { get; set; } = 384;
}