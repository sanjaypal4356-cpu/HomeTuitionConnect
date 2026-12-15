using System.ComponentModel.DataAnnotations;

namespace HomeTuitionConnect.Models.ViewModels
{
    public class ApplyQueryViewModel
    {
        [Required]
        public int QueryID { get; set; }

        public TuitionQuery? Query { get; set; }

        [Required(ErrorMessage = "Please write a brief pitch/message to the parent")]
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "Application pitch must be between 10 and 1000 characters")]
        [Display(Name = "Your Application Message / Pitch to Parent")]
        public string Message { get; set; } = string.Empty;
    }
}
