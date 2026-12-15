namespace HomeTuitionConnect.Models.ViewModels
{
    public class ParentDashboardViewModel
    {
        public User ParentUser { get; set; } = new();
        public Parent ParentProfile { get; set; } = new();
        public int TotalQueriesCount { get; set; }
        public int OpenQueriesCount { get; set; }
        public int AssignedQueriesCount { get; set; }
        public int ClosedQueriesCount { get; set; }
        public int TotalApplicationsReceived { get; set; }

        public List<ParentQueryItemViewModel> Queries { get; set; } = new();
    }

    public class ParentQueryItemViewModel
    {
        public TuitionQuery Query { get; set; } = new();
        public List<ApplicationApplicantViewModel> Applications { get; set; } = new();
    }

    public class ApplicationApplicantViewModel
    {
        public int ApplicationID { get; set; }
        public int QueryID { get; set; }
        public int TeacherID { get; set; }
        public string TeacherName { get; set; } = string.Empty;
        public string TeacherEmail { get; set; } = string.Empty;
        public string TeacherPhone { get; set; } = string.Empty;
        public string Qualification { get; set; } = string.Empty;
        public string Subjects { get; set; } = string.Empty;
        public string Experience { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public decimal Fees { get; set; }
        public string Availability { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
        public DateTime AppliedDate { get; set; }
    }
}
