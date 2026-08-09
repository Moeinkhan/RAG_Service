using LLama;
using LLama.Common;
using LLama.Sampling;
using RagServiceApi.Models;

namespace RagServiceApi.Services;

public class LLMService
{
    private readonly LLamaWeights _weights;
    private readonly ModelParams _modelParams;

    public LLMService(LLMOptions options)
    {
        if (!File.Exists(options.ModelPath))
        {
            throw new FileNotFoundException(
                $"File Not Found:\n{options.ModelPath}");
        }

        _modelParams = new ModelParams(options.ModelPath)
        {
            ContextSize = 4096,
            GpuLayerCount = 0
        };

        _weights = LLamaWeights.LoadFromFile(_modelParams);
    }


    public async Task<string> GenerateAsync(string prompt)
    {
        using var context = _weights.CreateContext(_modelParams);

        var executor = new InteractiveExecutor(context);

        var inferenceParams = new InferenceParams
        {
            MaxTokens = 1024,

            AntiPrompts = new[]
            {
                "<|im_end|>",
                "<|im_start|>"
            },

            SamplingPipeline = new DefaultSamplingPipeline
            {
                Temperature = 0.2f,
                TopP = 0.9f
            },

            OverflowStrategy = ContextOverflowStrategy.TruncateAndReprefill
        };

        var result = new System.Text.StringBuilder();

        await foreach (var text in executor.InferAsync(prompt, inferenceParams))
        {
            result.Append(text);
        }

        return result.ToString().Trim();
    }


    public async IAsyncEnumerable<string> GenerateStreamAsync(
    string prompt,
    [System.Runtime.CompilerServices.EnumeratorCancellation]
    CancellationToken cancellationToken = default)
    {
        using var context = _weights.CreateContext(_modelParams);

        var executor = new InteractiveExecutor(context);

        var inferenceParams = new InferenceParams
        {
            MaxTokens = 1024,

            AntiPrompts = new[]
            {
                "<|im_end|>",
                "<|im_start|>"
            },

            SamplingPipeline = new DefaultSamplingPipeline
            {
                Temperature = 0.2f,
                TopP = 0.9f
            },

            OverflowStrategy = ContextOverflowStrategy.TruncateAndReprefill
        };

        await foreach (var text in executor.InferAsync(
            prompt,
            inferenceParams)
            .WithCancellation(cancellationToken))
        {
            yield return text;
        }
    }
}