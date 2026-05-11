using Google.Cloud.Firestore;  // <-- Add this line
namespace ProjectManagementApi.Models;

[FirestoreData]
public class Worker
{
    [FirestoreDocumentId] // <-- Add this
    public string Id { get; set; }

    [FirestoreProperty]  // <-- Add this
    public string Name { get; set; }

    [FirestoreProperty]  // <-- Add this
    public string JobTitle { get; set; }

    [FirestoreProperty]  // <-- Add this
    public int ExperienceYears { get; set; }

    [FirestoreProperty]  // <-- Add this
    public string Email { get; set; }

    [FirestoreProperty]  // <-- Add this
    public long Phone { get; set; }

    [FirestoreProperty]  // <-- Add this
    public string Gender { get; set; }

    [FirestoreProperty]  // <-- Add this
    public DateTime DateOfBirth { get; set; }

    [FirestoreProperty]  // <-- Add this
    public string ActualDisposition { get; set; }

    [FirestoreProperty]  // <-- Add this
    public List<string> Languages { get; set; }

    [FirestoreProperty]  // <-- Add this
    public string Address { get; set; }

    [FirestoreProperty]  // <-- Add this
    public List<string> Skills { get; set; }

    [FirestoreProperty]  // <-- Add this
    public List<string> Certifications { get; set; }
<<<<<<< HEAD
=======
    [FirestoreProperty]  // <-- Add this
    public string status { get; set; }
    [FirestoreProperty]  // <-- Add this
    public string attendance { get; set; }
>>>>>>> a22e910 (Initial clean commit)
}
