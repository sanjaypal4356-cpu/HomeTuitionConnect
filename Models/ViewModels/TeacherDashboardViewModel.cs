namespace HomeTuitionConnect.Models.ViewModels
{
    public class TeacherDashboardViewModel
    {
        public User TeacherUser { get; set; } = new();
        public Teacher TeacherProfile { get; set; } = new();

        // Search & Filter criteria
        public string? SearchClass { get; set; }
        public string? SearchSubject { get; set; }
        public string? SearchLocation { get; set; }

        // Counts
        public int TotalAvailableQueries { get; set; }
        public int TotalMyApplications { get; set; }
        public int AcceptedApplicationsCount { get; set; }
        public int PendingApplicationsCount { get; set; }

        // Open queries matching filter
        public List<TeacherQueryCardViewModel> AvailableQueries { get; set; } = new();

        // Applications submitted by this teacher
        public List<TeacherApplicationTrackerViewModel> MyApplications { get; set; } = new();
    }

    public class TeacherQueryCardViewModel
    {
        public int QueryID { get; set; }
        public string Class { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public decimal Budget { get; set; }
        public string PreferredTime { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = "Open";
        public DateTime DatePosted { get; set; }
        public string ParentName { get; set; } = string.Empty;
        public bool AlreadyApplied { get; set; }
        public string? ApplicationStatus { get; set; }
    }

    public class TeacherApplicationTrackerViewModel
    {
        public int ApplicationID { get; set; }
        public int QueryID { get; set; }
        public string Class { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string QueryLocation { get; set; } = string.Empty;
        public decimal Budget { get; set; }
        public string PreferredTime { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
        public DateTime AppliedDate { get; set; }
        public string ParentName { get; set; } = string.Empty;

        // Revealed only if Status == "Accepted"
        public string? ParentPhone { get; set; }
        public string? ParentAddress { get; set; }
    }
}
