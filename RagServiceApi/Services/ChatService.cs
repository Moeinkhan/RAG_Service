using LLama;
using LLama.Common;
using LLama.Sampling;
using RagServiceApi.Models;

namespace RagServiceApi.Services;

public class ChatService
{
    private readonly LLamaWeights _weights;
    private readonly ModelParams _modelParams;

    public ChatService(LLMOptions options)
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

            OverflowStrategy =
                ContextOverflowStrategy.TruncateAndReprefill
        };

        var result = new System.Text.StringBuilder();

        await foreach (var text in executor.InferAsync(
            prompt,
            inferenceParams))
        {
            result.Append(text);
        }

        return result.ToString().Trim();
    }
}