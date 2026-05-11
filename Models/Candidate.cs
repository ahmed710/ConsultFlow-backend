using Google.Cloud.Firestore;
using ProjectManagementApi.Models.Enums;

namespace ProjectManagementApi.Models;

[FirestoreData]
public class Candidate
{
    [FirestoreDocumentId]
    public string Id { get; set; }

    [FirestoreProperty]
    public string FullName { get; set; }

    [FirestoreProperty]
    public double Rating { get; set; }

    [FirestoreProperty]
    public string JobTitle { get; set; }

    [FirestoreProperty]
    public string JobType { get; set; }

    [FirestoreProperty]
    public string Availability { get; set; }

    [FirestoreProperty]
    public string Location { get; set; }

    [FirestoreProperty]
    public int ExperienceYears { get; set; }

    [FirestoreProperty]
    public string SalaryRange { get; set; }

    [FirestoreProperty]
    public string Education { get; set; }

    [FirestoreProperty]
    public string About { get; set; }

    [FirestoreProperty]
    public List<Project> Projects { get; set; }

    [FirestoreProperty]
    public List<Certification> Certifications { get; set; }

    [FirestoreProperty]
    public JobPreference JobPreferences { get; set; }

    [FirestoreProperty]
    public List<Experience> Experiences { get; set; }

    [FirestoreProperty]
    public PersonalInfo PersonalInformation { get; set; }

    [FirestoreProperty]
    public List<Skill> Skills { get; set; }

    [FirestoreProperty]
    public string Portfolio { get; set; }
}