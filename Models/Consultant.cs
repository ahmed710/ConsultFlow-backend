using Google.Cloud.Firestore;
using ProjectManagementApi.Models.Enums;

namespace ProjectManagementApi.Models;

[FirestoreData]
public class Consultant : Worker
{
    [FirestoreProperty]
    public DateTime Availability
    {
        get => _availability;
        set => _availability = DateTime.SpecifyKind(value, DateTimeKind.Utc);
    }
    private DateTime _availability;
    [FirestoreProperty] public AvailabilityStatus AvailabilityStatus { get; set; }
    [FirestoreProperty] public string PaperRediness { get; set; }
    [FirestoreProperty] public double TotalWorkload { get; set; }
<<<<<<< HEAD
=======
    [FirestoreProperty]  // <-- Add this
    public string status { get; set; }
    [FirestoreProperty]  // <-- Add this
    public string attendance { get; set; }
>>>>>>> a22e910 (Initial clean commit)
}
