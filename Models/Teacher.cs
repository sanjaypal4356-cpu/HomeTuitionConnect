namespace HomeTuitionConnect.Models
{
    public class Teacher
    {
        public int TeacherID { get; set; }
        public int UserID { get; set; }
        public string Qualification { get; set; } = string.Empty;
        public string Subjects { get; set; } = string.Empty;
        public string Experience { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public decimal Fees { get; set; }
        public string Availability { get; set; } = string.Empty;

        // Navigation property for joined data
        public User? User { get; set; }
    }
}
