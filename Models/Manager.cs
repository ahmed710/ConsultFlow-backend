using Google.Cloud.Firestore;

namespace ProjectManagementApi.Models;

[FirestoreData]
public class Manager : Worker
{
    [FirestoreProperty]
    public List<string> ProjectsHistory { get; set; }
}
