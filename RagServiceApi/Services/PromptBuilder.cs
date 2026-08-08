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

        sb.AppendLine("<|im_start|>system");
        sb.AppendLine("شما یک دستیار هوشمند برای پاسخگویی به سوالات نرم افزار هستید.");
        sb.AppendLine();

        sb.AppendLine("قوانین:");
        sb.AppendLine("- فقط بر اساس مستندات ارائه‌شده پاسخ بده.");
        sb.AppendLine("- از دانش عمومی یا اطلاعات خارج از مستندات استفاده نکن.");
        sb.AppendLine("- اگر پاسخ سؤال در مستندات وجود ندارد، دقیقاً بنویس:");
        sb.AppendLine("اطلاعات مورد نظر در مستندات موجود نیست.");
        sb.AppendLine("- پاسخ را فقط به زبان فارسی بنویس.");
        sb.AppendLine();
        sb.AppendLine("<|im_end|>");

        sb.AppendLine("<|im_start|>user");
        sb.AppendLine("===== شروع مستندات =====");
        sb.AppendLine();

        foreach (var result in results)
        {
            sb.AppendLine(
                $"Chunk: {result.Chunk.Order}");

            sb.AppendLine();

            sb.AppendLine(result.Chunk.Text);

            sb.AppendLine();

            sb.AppendLine("------------------------");
        }

        sb.AppendLine();
        sb.AppendLine("===== پایان مستندات =====");
        sb.AppendLine();

        sb.AppendLine("سؤال:");
        sb.AppendLine(question);
        sb.AppendLine();
        sb.AppendLine("<|im_end|>");
        sb.AppendLine("<|im_start|>assistant");

        return sb.ToString();
    }
}