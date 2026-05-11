using Microsoft.AspNetCore.Mvc;
using ProjectManagementApi.Services;

namespace ProjectManagementApi.Controllers
{
    [ApiController]
    [Route("api/ai")]
    public class AiController : ControllerBase
    {
        private readonly AiService _aiService;

        public AiController(AiService aiService)
        {
            _aiService = aiService; 
        }

        [HttpPost("simulate")]
        public async Task<IActionResult> Simulate([FromBody] PromptDto dto)
        {
            var result = await _aiService.AskAI(dto.Prompt);
            return Ok(new { result });
        }
    }

    public class PromptDto
    {
        public string Prompt { get; set; }
    }
}
