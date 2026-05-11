using Microsoft.AspNetCore.Mvc;
using ProjectManagementApi.Services;

namespace ProjectManagementApi.Controllers
{
    [ApiController]
    [Route("api/ai")]
    public class OrToolsController : ControllerBase
    {
        private readonly OrTools _aiService;

        public OrToolsController(OrTools aiService)
        {
            _aiService = aiService;
        }

        [HttpPost("solve")]
        public async Task<IActionResult> Solve([FromBody] object data)
        {
            var result = await _aiService.SolveAsync(data);
            return Ok(result);
        }
    }
}
