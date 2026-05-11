using Google.Cloud.Firestore;
using ProjectManagementApi.Models.Enums;

namespace ProjectManagementApi.Models;

[FirestoreData]
public class PersonalInfo
{
    [FirestoreProperty]
    public string Email { get; set; }

    [FirestoreProperty]
    public string Phone { get; set; }

    [FirestoreProperty]
    public string Gender { get; set; }

    [FirestoreProperty]
    public DateTime DateOfBirth { get; set; }

    [FirestoreProperty]
    public string Nationality { get; set; }

    [FirestoreProperty]
    public List<string> Languages { get; set; }

    [FirestoreProperty]
    public string Address { get; set; }
}