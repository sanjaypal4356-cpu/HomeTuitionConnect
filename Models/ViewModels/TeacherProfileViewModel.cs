using System.ComponentModel.DataAnnotations;

namespace HomeTuitionConnect.Models.ViewModels
{
    public class TeacherProfileViewModel
    {
        public int TeacherID { get; set; }
        public int UserID { get; set; }

        [Required(ErrorMessage = "Full Name is required")]
        [Display(Name = "Full Name")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Email Address (Login ID)")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Valid phone number required")]
        [Display(Name = "Contact Phone Number")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Highest Qualification is required")]
        [Display(Name = "Highest Educational Qualification")]
        public string Qualification { get; set; } = string.Empty;

        [Required(ErrorMessage = "Subjects offered are required")]
        [Display(Name = "Subjects Offered")]
        public string Subjects { get; set; } = string.Empty;

        [Required(ErrorMessage = "Teaching experience is required")]
        [Display(Name = "Teaching Experience")]
        public string Experience { get; set; } = string.Empty;

        [Required(ErrorMessage = "Preferred teaching location is required")]
        [Display(Name = "Preferred Teaching Location / Area")]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "Expected monthly fees are required")]
        [Range(100, 1000000, ErrorMessage = "Please enter valid fees")]
        [Display(Name = "Expected Monthly Fees (₹)")]
        public decimal Fees { get; set; }

        [Required(ErrorMessage = "Availability schedule is required")]
        [Display(Name = "Teaching Availability (Days / Hours)")]
        public string Availability { get; set; } = string.Empty;
    }
}
