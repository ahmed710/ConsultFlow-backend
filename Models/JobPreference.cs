using Google.Cloud.Firestore;
using ProjectManagementApi.Models.Enums;

namespace ProjectManagementApi.Models;

[FirestoreData]
public class JobPreference
{
    [FirestoreProperty]
    public string PreferredJobType { get; set; }

    [FirestoreProperty]
    public string PreferredSalary { get; set; }

    [FirestoreProperty]
    public string Availability { get; set; }

    [FirestoreProperty]
    public string PreferredLocation { get; set; }
}