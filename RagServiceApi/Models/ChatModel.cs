namespace RagServiceApi.Models;

public class ChatRequest
{
    public string Question { get; set; } = string.Empty;
}

public class ChatResponse
{
    public string Answer { get; set; } = string.Empty;

    public List<SourceResponse> Sources { get; set; } = new();
}

public class SourceResponse
{
    public string DocumentName { get; set; } = string.Empty;

    public int Chunk { get; set; }

    public double Score { get; set; }

    public string Text { get; set; } = string.Empty;
}