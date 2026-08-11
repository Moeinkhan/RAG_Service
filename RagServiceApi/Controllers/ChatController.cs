using Microsoft.AspNetCore.Mvc;
using RagServiceApi.Models;
using RagServiceApi.Services;

namespace RagServiceApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly SearchService _searchService;
    private readonly PromptBuilder _promptBuilder;
    private readonly LLMService _chatService;

    public ChatController(
        SearchService searchService,
        PromptBuilder promptBuilder,
        LLMService chatService)
    {
        _searchService = searchService;
        _promptBuilder = promptBuilder;
        _chatService = chatService;
    }


    [HttpPost]
    public async Task<ActionResult<ChatResponse>> Chat([FromBody] ChatRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
        {
            return BadRequest(new
            {
                error = "Question is required."
            });
        }

        var results = await _searchService.SearchAsync(request.Question, top:3, minScore: (float)0.83);

        if (results.Count == 0)
        {
            return Ok(new ChatResponse
            {
                Answer = "اطلاعات مورد نظر در مستندات موجود نیست.",
                Sources = new List<SourceResponse>()
            });
        }

        var prompt =  _promptBuilder.Build(request.Question, results);

        var answer = await _chatService.GenerateAsync(prompt);

        var response = new ChatResponse
        {
            Answer = answer,

            Sources = results.Select(x => new SourceResponse
            {
                DocumentName = x.Chunk.DocumentName,
                Chunk = x.Chunk.Order,
                Score = x.Score,
                Text = x.Chunk.Text
            }).ToList()
        };

        return Ok(response);
    }


    [HttpPost("Stream")]
    public async Task ChatStream([FromBody] ChatRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
        {
            Response.StatusCode = StatusCodes.Status400BadRequest;

            await Response.WriteAsJsonAsync(
                new
                {
                    error = "Question is required."
                },
                cancellationToken);

            return;
        }

        var results = await _searchService.SearchAsync(request.Question, top: 3, minScore: (float)0.83);

        if (results.Count == 0)
        {
            Response.ContentType = "text/plain; charset=utf-8";
            await Response.WriteAsync("اطلاعات مورد نظر در مستندات موجود نیست.", cancellationToken);
            return;
        }

        var prompt = _promptBuilder.Build(request.Question, results);

        Response.StatusCode = StatusCodes.Status200OK;
        Response.ContentType = "text/plain; charset=utf-8";

        await foreach (var text in _chatService.GenerateStreamAsync(prompt, cancellationToken))
        {
            await Response.WriteAsync(text, cancellationToken);

            await Response.Body.FlushAsync(cancellationToken);
        }
    }
}