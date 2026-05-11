using Google.Cloud.Firestore;
using Microsoft.AspNetCore.Mvc;
using ProjectManagementApi.Models;
using ProjectManagementApi.Services;

namespace ProjectManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CandidatesController : ControllerBase
    {
        private readonly CollectionReference _candidates;

        public CandidatesController(FirestoreService firestore)
        {
            _candidates = firestore.Db.Collection("candidates");
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var snapshot = await _candidates.GetSnapshotAsync();
            return Ok(snapshot.Documents.Select(d => d.ConvertTo<Candidate>()));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var doc = await _candidates.Document(id).GetSnapshotAsync();
            return doc.Exists ? Ok(doc.ConvertTo<Candidate>()) : NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Candidate candidate)
        {
            var doc = await _candidates.AddAsync(candidate);
            candidate.Id = doc.Id;
            return CreatedAtAction(nameof(Get), new { id = candidate.Id }, candidate);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, Candidate candidate)
        {
            await _candidates.Document(id).SetAsync(candidate, SetOptions.Overwrite);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _candidates.Document(id).DeleteAsync();
            return NoContent();
        }
    }
}