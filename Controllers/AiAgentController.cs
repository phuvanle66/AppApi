using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AppApi.Dtos;
using AppApi.Services;

namespace AppApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Authorize]
public class AiAgentController : ControllerBase
{
    private readonly AiAgentService _aiAgent;

    public AiAgentController(AiAgentService aiAgent)
    {
        _aiAgent = aiAgent;
    }

    [HttpPost("chat")]
    public async Task<ActionResult<string>> Chat([FromBody] AiChatRequestDto request)
    {
        var answer = await _aiAgent.ChatAsync(request.Message);
        return Ok(new { answer });
    }
}