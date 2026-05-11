using Google.Cloud.Firestore;
using ProjectManagementApi.Models.Enums;

namespace ProjectManagementApi.Models;

[FirestoreData]
public class Skill
{
    [FirestoreProperty]
    public string Name { get; set; }

    [FirestoreProperty]
    public int Percentage { get; set; }
}