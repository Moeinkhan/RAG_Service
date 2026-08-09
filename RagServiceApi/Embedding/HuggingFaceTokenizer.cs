using Tokenizers.HuggingFace.Tokenizer;

namespace RagServiceApi.Embedding;

public class HuggingFaceTokenizer
{
    private readonly Tokenizer _tokenizer;

    public HuggingFaceTokenizer(string tokenizerPath)
    {
        _tokenizer = Tokenizer.FromFile(tokenizerPath);
    }

    public Encoding Encode(string text)
    {
        return _tokenizer
            .Encode(text, true)
            .First();
    }

    public int CountTokens(string text)
    {
        return Encode(text).Ids.Count;
    }
}