using Google.Cloud.Firestore;
namespace ProjectManagementApi.Models
{
	public class HrmStatsDto
	{
		[FirestoreDocumentId]
		public string Id { get; set; }
		[FirestoreProperty]
		public int TotalEmployees { get; set; }
		[FirestoreProperty]
		public int NewEmployees { get; set; }
		[FirestoreProperty]
		public int ResignedEmployees { get; set; }
		[FirestoreProperty]
		public int TotalApplicants { get; set; }
		[FirestoreProperty]
		public int PresentToday { get; set; }
		[FirestoreProperty]
		public int LateToday { get; set; }
		[FirestoreProperty]
		public int AbsentToday { get; set; }
		[FirestoreProperty]
		public int PermissionToday { get; set; }
		[FirestoreProperty]
		public Dictionary<string, int> EmployeesByDepartment { get; set; }
	}
}