using Google.Cloud.Firestore;
using Microsoft.AspNetCore.Mvc;
using ProjectManagementApi.Models;
using ProjectManagementApi.Services;

[ApiController]
[Route("api/managers")]
public class ManagersController : ControllerBase
{
    private readonly CollectionReference _managers;

    public ManagersController(FirestoreService firestore)
    {
        _managers = firestore.Db.Collection("managers");
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok((await _managers.GetSnapshotAsync()).Documents.Select(d => d.ConvertTo<Manager>()));

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(string id)
    {
        var doc = await _managers.Document(id).GetSnapshotAsync();
        return doc.Exists ? Ok(doc.ConvertTo<Manager>()) : NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Manager manager)
    {
        var doc = await _managers.AddAsync(manager);
        manager.Id = doc.Id;
        return CreatedAtAction(nameof(Get), new { id = manager.Id }, manager);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, Manager manager)
    {
        await _managers.Document(id).SetAsync(manager, SetOptions.Overwrite);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        await _managers.Document(id).DeleteAsync();
        return NoContent();
    }
}
