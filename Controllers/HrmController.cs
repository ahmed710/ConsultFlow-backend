using Microsoft.AspNetCore.Mvc;
using ProjectManagementApi.Services;

[ApiController]
[Route("api/[controller]")]
public class HrmController : ControllerBase
{

    private readonly FirestoreService _firestoreService;

    public HrmController(FirestoreService firestoreService)
    {
        _firestoreService = firestoreService;
    }

    [HttpGet("stats")]
    public async Task<IActionResult>   GetStats()
    {
        var stats = await _firestoreService.GetHrmStatsAsync();
        return Ok(stats);
    }
}