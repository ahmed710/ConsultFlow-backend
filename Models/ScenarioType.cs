using Google.Cloud.Firestore;
using ProjectManagementApi.Models.Enums;

namespace ProjectManagementApi.Models;

[FirestoreData]
public class ScenarioType
{
    [FirestoreDocumentId]
    public string Id { get; set; }

    [FirestoreProperty] public ScenarioTypeEnum Type { get; set; }
    [FirestoreProperty] public string ProjectId { get; set; }
    [FirestoreProperty] public string WorkerId { get; set; }
}
