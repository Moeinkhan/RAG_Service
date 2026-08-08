using System.Text;
using RagServiceApi.Models;

namespace RagServiceApi.Services;

public class PromptBuilder
{
    public string Build(
        string question,
        IReadOnlyList<SearchResult> results)
    {
        var sb = new StringBuilder();

        sb.AppendLine("شما یک دستیار هوشمند برای پاسخگویی به سوالات نرم افزار هستید.");
        sb.AppendLine();

        sb.AppendLine("فقط بر اساس مستندات زیر پاسخ بده.");
        sb.AppendLine();

        sb.AppendLine("اگر پاسخ داخل مستندات نبود فقط بنویس:");
        sb.AppendLine("اطلاعات مورد نظر در مستندات موجود نیست.");
        sb.AppendLine();

        sb.AppendLine("========================");

        foreach (var result in results)
        {
            sb.AppendLine(
                $"Document: {result.Chunk.DocumentName}");

            sb.AppendLine(
                $"Chunk: {result.Chunk.Order}");

            sb.AppendLine();

            sb.AppendLine(result.Chunk.Text);

            sb.AppendLine();

            sb.AppendLine("------------------------");
        }

        sb.AppendLine();

        sb.AppendLine($"سوال:");

        sb.AppendLine(question);

        sb.AppendLine();

        sb.AppendLine("پاسخ:");

        return sb.ToString();
    }
}