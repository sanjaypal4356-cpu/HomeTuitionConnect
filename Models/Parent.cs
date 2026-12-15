namespace HomeTuitionConnect.Models
{
    public class Parent
    {
        public int ParentID { get; set; }
        public int UserID { get; set; }
        public string Address { get; set; } = string.Empty;

        // Navigation property for joined data
        public User? User { get; set; }
    }
}
