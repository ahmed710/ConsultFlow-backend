using Google.Cloud.Firestore;
using Microsoft.AspNetCore.Mvc;
using ProjectManagementApi.Models;
using ProjectManagementApi.Services;

[ApiController]
[Route("api/scenariotypes")]
public class ScenarioTypesController : ControllerBase
{
    private readonly CollectionReference _scenarioTypes;

    public ScenarioTypesController(FirestoreService firestore)
    {
        _scenarioTypes = firestore.Db.Collection("scenarioTypes");
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok((await _scenarioTypes.GetSnapshotAsync()).Documents.Select(d => d.ConvertTo<ScenarioType>()));

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(string id)
    {
        var doc = await _scenarioTypes.Document(id).GetSnapshotAsync();
        return doc.Exists ? Ok(doc.ConvertTo<ScenarioType>()) : NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> Create(ScenarioType scenario)
    {
        var doc = await _scenarioTypes.AddAsync(scenario);
        scenario.Id = doc.Id;
        return CreatedAtAction(nameof(Get), new { id = scenario.Id }, scenario);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, ScenarioType scenario)
    {
        await _scenarioTypes.Document(id).SetAsync(scenario, SetOptions.Overwrite);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        await _scenarioTypes.Document(id).DeleteAsync();
        return NoContent();
    }
}
