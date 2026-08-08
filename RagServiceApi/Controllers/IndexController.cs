using Microsoft.AspNetCore.Mvc;
using RagServiceApi.Services;

namespace RagServiceApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IndexController : ControllerBase
{
    private readonly DocumentIndexer _documentIndexer;

    public IndexController(DocumentIndexer documentIndexer)
    {
        _documentIndexer = documentIndexer;
    }

    [HttpPost("{fileName}")]
    public async Task<IActionResult> Index(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return BadRequest(new
            {
                error = "FileName is required."
            });
        }

        try
        {
            await _documentIndexer.IndexAsync(fileName);

            return Ok(new
            {
                message = "Document indexed successfully.",
                fileName
            });
        }
        catch (FileNotFoundException ex)
        {
            return NotFound(new
            {
                error = ex.Message
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                error = "An error occurred while indexing the document.",
                details = ex.Message
            });
        }
    }


    [HttpDelete("{fileName}")]
    public async Task<IActionResult> Delete(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return BadRequest(new
            {
                error = "FileName is required."
            });
        }

        try
        {
            await _documentIndexer.DeleteAsync(fileName);

            return Ok(new
            {
                message = "Document index deleted successfully.",
                fileName
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                error = ex.Message
            });
        }
    }
}