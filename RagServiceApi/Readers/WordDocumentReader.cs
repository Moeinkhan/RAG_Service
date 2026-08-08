using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using WordDocument = RagServiceApi.Models.Document;

namespace RagServiceApi.Readers;

public class WordDocumentReader
{
    public WordDocument Read(string filePath)
    {
        var document = new WordDocument
        {
            Name = Path.GetFileName(filePath)
        };

        using var wordDocument = WordprocessingDocument.Open(filePath, false);

        var body = wordDocument.MainDocumentPart?.Document.Body;

        if (body == null)
            return document;

        foreach (var paragraph in body.Elements<Paragraph>())
        {
            var text = paragraph.InnerText;

            if (string.IsNullOrWhiteSpace(text))
                continue;

            document.Paragraphs.Add(text.Trim());
        }

        return document;
    }
}