using Google.Cloud.Firestore;
using Microsoft.AspNetCore.Mvc;
using ProjectManagementApi.Models;
using ProjectManagementApi.Services;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly CollectionReference _projects;

    public ProjectsController(FirestoreService firestore)
    {
        _projects = firestore.Db.Collection("projects");
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var snapshot = await _projects.GetSnapshotAsync();
        var projects = snapshot.Documents.Select(d => d.ConvertTo<Project>());
        return Ok(projects);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(string id)
    {
        var doc = await _projects.Document(id).GetSnapshotAsync();
        if (!doc.Exists) return NotFound();
        return Ok(doc.ConvertTo<Project>());
    }

    [HttpPost]
    public async Task<IActionResult> Create(Project project)
    {
        var doc = await _projects.AddAsync(project);
        project.Id = doc.Id;
        return CreatedAtAction(nameof(Get), new { id = project.Id }, project);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, Project project)
    {
        await _projects.Document(id).SetAsync(project, SetOptions.Overwrite);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        await _projects.Document(id).DeleteAsync();
        return NoContent();
    }
}
