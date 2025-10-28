using System.ComponentModel.DataAnnotations;

namespace midterm_project.Models
{
    public class Bug
    {
        public int BugId { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        public string? StepsToReproduce { get; set; }

        public string? EvidenceLinks { get; set; }

        public string? Severity { get; set; }

        public string? Status { get; set; }

        [Display(Name = "Screenshot")]
        public string? ScreenshotPath { get; set; }
    }
}