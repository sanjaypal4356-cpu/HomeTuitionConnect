namespace HomeTuitionConnect.Models.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalParents { get; set; }
        public int TotalTeachers { get; set; }
        public int OpenQueries { get; set; }
        public int TotalQueries { get; set; }
        public int TotalApplications { get; set; }
        public int CurrentAdminUserId { get; set; }

        public List<AdminUserRowViewModel> Users { get; set; } = new();
        public List<AdminQueryRowViewModel> Queries { get; set; } = new();
        public List<AdminApplicationRowViewModel> Applications { get; set; } = new();
    }

    public class AdminUserRowViewModel
    {
        public int UserID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string ExtraDetails { get; set; } = string.Empty;
    }

    public class AdminQueryRowViewModel
    {
        public int QueryID { get; set; }
        public int ParentID { get; set; }
        public string ParentName { get; set; } = string.Empty;
        public string ParentEmail { get; set; } = string.Empty;
        public string Class { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public decimal Budget { get; set; }
        public string PreferredTime { get; set; } = string.Empty;
        public string Status { get; set; } = "Open";
        public DateTime DatePosted { get; set; }
        public int ApplicationCount { get; set; }
    }

    public class AdminApplicationRowViewModel
    {
        public int ApplicationID { get; set; }
        public int QueryID { get; set; }
        public string QueryTitle { get; set; } = string.Empty; // e.g. "Class 10 - Mathematics"
        public string ParentName { get; set; } = string.Empty;
        public int TeacherID { get; set; }
        public string TeacherName { get; set; } = string.Empty;
        public string TeacherEmail { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
        public DateTime AppliedDate { get; set; }
    }
}
