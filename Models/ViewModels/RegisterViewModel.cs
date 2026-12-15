using System.ComponentModel.DataAnnotations;

namespace HomeTuitionConnect.Models.ViewModels
{
    public class RegisterViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Full Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        [Display(Name = "Full Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please confirm your password")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Please enter a valid phone number")]
        [Display(Name = "Phone Number")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select your role")]
        public string Role { get; set; } = "Parent"; // 'Parent' or 'Teacher'

        // Parent specific fields
        [Display(Name = "Home Address / Locality")]
        public string? Address { get; set; }

        // Teacher specific fields
        [Display(Name = "Highest Educational Qualification")]
        public string? Qualification { get; set; }

        [Display(Name = "Subjects Offered")]
        public string? Subjects { get; set; }

        [Display(Name = "Teaching Experience (Years/Details)")]
        public string? Experience { get; set; }

        [Display(Name = "Preferred Teaching Location / Area")]
        public string? Location { get; set; }

        [Display(Name = "Expected Monthly Fees (₹)")]
        [Range(0, 1000000, ErrorMessage = "Fees must be a positive amount")]
        public decimal? Fees { get; set; }

        [Display(Name = "Teaching Availability (Days / Hours)")]
        public string? Availability { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Role == "Parent")
            {
                if (string.IsNullOrWhiteSpace(Address))
                {
                    yield return new ValidationResult("Address is required for Parents", new[] { nameof(Address) });
                }
            }
            else if (Role == "Teacher")
            {
                if (string.IsNullOrWhiteSpace(Qualification))
                    yield return new ValidationResult("Qualification is required for Tutors", new[] { nameof(Qualification) });

                if (string.IsNullOrWhiteSpace(Subjects))
                    yield return new ValidationResult("Subjects are required for Tutors", new[] { nameof(Subjects) });

                if (string.IsNullOrWhiteSpace(Experience))
                    yield return new ValidationResult("Teaching Experience is required for Tutors", new[] { nameof(Experience) });

                if (string.IsNullOrWhiteSpace(Location))
                    yield return new ValidationResult("Preferred Location is required for Tutors", new[] { nameof(Location) });

                if (!Fees.HasValue || Fees.Value <= 0)
                    yield return new ValidationResult("Please enter valid expected monthly fees", new[] { nameof(Fees) });

                if (string.IsNullOrWhiteSpace(Availability))
                    yield return new ValidationResult("Availability details are required for Tutors", new[] { nameof(Availability) });
            }
            else
            {
                yield return new ValidationResult("Invalid role selected. Must be Parent or Teacher.", new[] { nameof(Role) });
            }
        }
    }
}
