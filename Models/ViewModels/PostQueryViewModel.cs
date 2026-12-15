using System.ComponentModel.DataAnnotations;

namespace HomeTuitionConnect.Models.ViewModels
{
    public class PostQueryViewModel
    {
        [Required(ErrorMessage = "Class / Grade is required (e.g. Class 10, Class 12, Grade 8)")]
        [Display(Name = "Class / Grade")]
        [StringLength(50)]
        public string Class { get; set; } = string.Empty;

        [Required(ErrorMessage = "Subject(s) are required")]
        [Display(Name = "Subject(s) Needed")]
        [StringLength(100)]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Location / Area is required")]
        [Display(Name = "Locality / Location")]
        [StringLength(150)]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "Monthly Budget is required")]
        [Range(100, 1000000, ErrorMessage = "Please enter a realistic monthly budget (min ₹100)")]
        [Display(Name = "Monthly Budget (₹)")]
        public decimal Budget { get; set; }

        [Required(ErrorMessage = "Preferred Time / Days is required")]
        [Display(Name = "Preferred Timings & Days")]
        [StringLength(100)]
        public string PreferredTime { get; set; } = string.Empty;

        [Display(Name = "Additional Requirements / Description")]
        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
        public string? Description { get; set; }
    }
}
