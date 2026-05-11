using Google.Cloud.Firestore;
using ProjectManagementApi.Models.Enums;

namespace ProjectManagementApi.Models;

[FirestoreData]
public class Experience
{
    [FirestoreProperty]
    public string Role { get; set; }

    [FirestoreProperty]
    public string Company { get; set; }

    [FirestoreProperty]
    public string Location { get; set; }

    [FirestoreProperty]
    public DateTime StartDate { get; set; }

    [FirestoreProperty]
    public DateTime EndDate { get; set; }

    [FirestoreProperty]
    public List<string> Responsibilities { get; set; }
}