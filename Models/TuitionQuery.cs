namespace HomeTuitionConnect.Models
{
    public class TuitionQuery
    {
        public int QueryID { get; set; }
        public int ParentID { get; set; }
        public string Class { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public decimal Budget { get; set; }
        public string PreferredTime { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = "Open"; // 'Open', 'Assigned', 'Closed'
        public DateTime DatePosted { get; set; }

        // Navigation / Joined Properties
        public Parent? Parent { get; set; }
        public User? ParentUser { get; set; }
        public int ApplicationCount { get; set; }
    }
}
