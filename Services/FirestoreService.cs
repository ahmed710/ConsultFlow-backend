using Google.Cloud.Firestore;
using ProjectManagementApi.Models;
using Google.Cloud.Firestore.V1;
using Google.Apis.Auth.OAuth2;

namespace ProjectManagementApi.Services
{
    public class FirestoreService
    {
        public FirestoreDb Db { get; }

        public FirestoreService()
        {
            var credentialPath = Path.Combine(
                AppContext.BaseDirectory,
                "Credentials",
                "firestore-key.json"
            );

            var credential = GoogleCredential
                .FromFile(credentialPath)
                .CreateScoped(FirestoreClient.DefaultScopes);

            var firestoreClient = new FirestoreClientBuilder
            {
                Credential = credential
            }.Build();

            Db = FirestoreDb.Create(
                "fluttertuto-345f6",
                firestoreClient
            );
        }

        public async Task<Consultant?> AddConsultantAsync(Consultant consultant)
        {
            var collection = Db.Collection("consultants");
            var docRef = await collection.AddAsync(consultant);
            consultant.Id = docRef.Id;
            return consultant;
        }

        public async Task CreateUserProfile(string uid, string name)
        {
            await Db.Collection("users").Document(uid).SetAsync(new
            {
                uid,
                name,
                createdAt = Timestamp.GetCurrentTimestamp()
            });
        }

        public async Task<Dictionary<string, object>?> GetUserProfile(string uid)
        {
            var snapshot = await Db
                .Collection("users")
                .Document(uid)
                .GetSnapshotAsync();

            return snapshot.Exists ? snapshot.ToDictionary() : null;
        }
<<<<<<< HEAD
=======
        public async Task<HrmStatsDto> GetHrmStatsAsync()
        {
            var workersSnapshot = await Db.Collection("consultants").GetSnapshotAsync();
            var usersSnapshot = await Db.Collection("users").GetSnapshotAsync();

            var stats = new HrmStatsDto
            {
                TotalEmployees = workersSnapshot.Count,

                TotalApplicants = usersSnapshot.Count,

                NewEmployees = workersSnapshot.Documents.Count(d =>
                    d.ContainsField("joinDate") &&
                    d.GetValue<Timestamp>("joinDate").ToDateTime() > DateTime.UtcNow.AddMonths(-1)
                ),

                ResignedEmployees = workersSnapshot.Documents.Count(d =>
                    d.ContainsField("status") &&
                    d.GetValue<string>("status") == "Resigned"
                ),

                PresentToday = workersSnapshot.Documents.Count(d =>
                    d.ContainsField("attendance") &&
                    d.GetValue<string>("attendance") == "Present"
                ),

                LateToday = workersSnapshot.Documents.Count(d =>
                    d.ContainsField("attendance") &&
                    d.GetValue<string>("attendance") == "Late"
                ),

                AbsentToday = workersSnapshot.Documents.Count(d =>
                    d.ContainsField("attendance") &&
                    d.GetValue<string>("attendance") == "Absent"
                ),

                PermissionToday = workersSnapshot.Documents.Count(d =>
                    d.ContainsField("attendance") &&
                    d.GetValue<string>("attendance") == "Permission"
                ),

                EmployeesByDepartment = workersSnapshot.Documents
                    .GroupBy(d => d.ContainsField("department") ? d.GetValue<string>("department") : "Unknown")
                    .ToDictionary(g => g.Key, g => g.Count())
            };

            return stats;
        }
>>>>>>> a22e910 (Initial clean commit)
    }
}
