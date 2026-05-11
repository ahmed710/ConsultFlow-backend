using Google.Cloud.Firestore;  // Keep this for Firestore integration
using ProjectManagementApi.Models.Enums;  // <-- Add this to reference the Priority enum

namespace ProjectManagementApi.Models
{
    [FirestoreData]
    public class Project
    {
        [FirestoreDocumentId]
        public string Id { get; set; }

        [FirestoreProperty]
        public string IdManager { get; set; }

        [FirestoreProperty]
        public string ClientId { get; set; }

        [FirestoreProperty]
        public string Name { get; set; }

        [FirestoreProperty]
        public string Description { get; set; }

        [FirestoreProperty]
        public DateTime StartDate { get; set; }

        [FirestoreProperty]
        public DateTime EndDate { get; set; }

        [FirestoreProperty]
        public string Status { get; set; }

        [FirestoreProperty]
        public Priority Priority { get; set; }  // <-- Now recognizes Priority enum

        [FirestoreProperty]
        public double RiskLevel { get; set; }

        [FirestoreProperty]
        public double Budget { get; set; }

        [FirestoreProperty]
        public List<string> AssignedTo { get; set; }

        [FirestoreProperty]
        public List<string> Tags { get; set; }
    }
}
