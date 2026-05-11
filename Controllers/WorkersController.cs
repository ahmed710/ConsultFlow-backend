using Google.Cloud.Firestore;
using Microsoft.AspNetCore.Mvc;
using ProjectManagementApi.Models;
using ProjectManagementApi.Services;

[ApiController]
[Route("api/workers")]
public class WorkersController : ControllerBase
{
    private readonly CollectionReference _workers;

    public WorkersController(FirestoreService firestore)
    {
        _workers = firestore.Db.Collection("workers");
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var snapshot = await _workers.GetSnapshotAsync();
        return Ok(snapshot.Documents.Select(d => d.ConvertTo<Worker>()));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(string id)
    {
        var doc = await _workers.Document(id).GetSnapshotAsync();
        return doc.Exists ? Ok(doc.ConvertTo<Worker>()) : NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Worker worker)
    {
        var doc = await _workers.AddAsync(worker);
        worker.Id = doc.Id;
        return CreatedAtAction(nameof(Get), new { id = worker.Id }, worker);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, Worker worker)
    {
        await _workers.Document(id).SetAsync(worker, SetOptions.Overwrite);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        await _workers.Document(id).DeleteAsync();
        return NoContent();
    }
}
