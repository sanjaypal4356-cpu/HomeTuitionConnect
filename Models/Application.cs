namespace HomeTuitionConnect.Models
{
    public class Application
    {
        public int ApplicationID { get; set; }
        public int QueryID { get; set; }
        public int TeacherID { get; set; }
        public string Message { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending"; // 'Pending', 'Accepted', 'Rejected'
        public DateTime AppliedDate { get; set; }

        // Navigation / Joined Properties
        public TuitionQuery? Query { get; set; }
        public Teacher? Teacher { get; set; }
        public User? TeacherUser { get; set; }
        public User? ParentUser { get; set; }
        public Parent? Parent { get; set; }
    }
}
