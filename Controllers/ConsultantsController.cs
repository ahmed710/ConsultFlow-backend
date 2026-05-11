using Google.Cloud.Firestore;
using Microsoft.AspNetCore.Mvc;
using ProjectManagementApi.Models;
using ProjectManagementApi.Services;

[ApiController]
[Route("api/consultants")]
public class ConsultantsController : ControllerBase
{
    private readonly CollectionReference _consultants;

    public ConsultantsController(FirestoreService firestore)
    {
        _consultants = firestore.Db.Collection("consultants");
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok((await _consultants.GetSnapshotAsync()).Documents.Select(d => d.ConvertTo<Consultant>()));

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(string id)
    {
        var doc = await _consultants.Document(id).GetSnapshotAsync();
        return doc.Exists ? Ok(doc.ConvertTo<Consultant>()) : NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Consultant consultant)
    {
        // Ensure all DateTime fields are UTC
        consultant.Availability = DateTime.SpecifyKind(consultant.Availability, DateTimeKind.Utc);
        consultant.DateOfBirth = DateTime.SpecifyKind(consultant.DateOfBirth, DateTimeKind.Utc);

        // Add to Firestore
        var doc = await _consultants.AddAsync(consultant);

        // Set the generated ID
        consultant.Id = doc.Id;

        return CreatedAtAction(nameof(Get), new { id = consultant.Id }, consultant);
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, Consultant consultant)
    {
        await _consultants.Document(id).SetAsync(consultant, SetOptions.Overwrite);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        await _consultants.Document(id).DeleteAsync();
        return NoContent();
    }
}
