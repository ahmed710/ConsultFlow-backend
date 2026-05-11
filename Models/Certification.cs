using Google.Cloud.Firestore;
using ProjectManagementApi.Models.Enums;

namespace ProjectManagementApi.Models;

[FirestoreData]
public class Certification
{
    [FirestoreProperty]
    public string Title { get; set; }

    [FirestoreProperty]
    public string Organization { get; set; }

    [FirestoreProperty]
    public int Year { get; set; }
}