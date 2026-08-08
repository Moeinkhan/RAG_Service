using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using RagServiceApi.Models;

namespace RagServiceApi.Embedding;

public class OnnxEmbeddingService
{
    private readonly InferenceSession _session;
    private readonly HuggingFaceTokenizer _tokenizer;


    public OnnxEmbeddingService(
        EmbeddingOptions options,
        HuggingFaceTokenizer tokenizer)
    {
        _tokenizer = tokenizer;

        _session = new InferenceSession(
            options.ModelPath);
    }


    public float[] CreateEmbedding(string text)
    {
        var encoded = _tokenizer.Encode(text);


        var inputIds = encoded.Ids
            .Select(x => (long)x)
            .ToArray();

        var attentionMask = Enumerable
            .Repeat(1L, inputIds.Length)
            .ToArray();


        var tokenTypeIds = new long[inputIds.Length];


        var inputIdsTensor =
            new DenseTensor<long>(
                inputIds,
                new[] { 1, inputIds.Length });


        var attentionTensor =
            new DenseTensor<long>(
                attentionMask,
                new[] { 1, attentionMask.Length });


        var tokenTypeTensor =
            new DenseTensor<long>(
                tokenTypeIds,
                new[] { 1, tokenTypeIds.Length });


        var inputs = new List<NamedOnnxValue>
    {
        NamedOnnxValue.CreateFromTensor(
            "input_ids",
            inputIdsTensor),

        NamedOnnxValue.CreateFromTensor(
            "attention_mask",
            attentionTensor),

        NamedOnnxValue.CreateFromTensor(
            "token_type_ids",
            tokenTypeTensor)
    };


        using var results = _session.Run(inputs);


        var output =
            results.First()
            .AsTensor<float>();


        var dimensions = output.Dimensions.ToArray();

        int tokenCount = dimensions[1];
        int embeddingSize = dimensions[2];


        var embedding = new float[embeddingSize];


        for (int token = 0; token < tokenCount; token++)
        {
            for (int i = 0; i < embeddingSize; i++)
            {
                embedding[i] += output[0, token, i];
            }
        }


        // Mean pooling
        long validTokens = attentionMask.Sum();

        for (int i = 0; i < embeddingSize; i++)
        {
            embedding[i] /= validTokens;
        }


        // Normalize
        var magnitude = Math.Sqrt(
            embedding.Sum(x => x * x));


        for (int i = 0; i < embedding.Length; i++)
        {
            embedding[i] /= (float)magnitude;
        }


        return embedding;
    }
}