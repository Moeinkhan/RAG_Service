namespace RagServiceApi.Models;

public class Document
{
    public string Name { get; set; } = string.Empty;
    public List<string> Paragraphs { get; set; } = new();
}