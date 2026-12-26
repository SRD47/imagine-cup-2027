using System.ComponentModel.DataAnnotations;

namespace ImagineCup2027.Components.Pages;

public sealed class ReportFormModel
{
    [Required(ErrorMessage = "Enter a title for the report.")]
    [StringLength(100, ErrorMessage = "The title must be 100 characters or fewer.")]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Category { get; set; } = "Operations";

    [Required]
    public string Severity { get; set; } = "Medium";

    [StringLength(120, ErrorMessage = "The location must be 120 characters or fewer.")]
    public string Location { get; set; } = string.Empty;

    public DateTime DateObserved { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Add a few details about the report.")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "Enter between 10 and 2000 characters.")]
    public string Description { get; set; } = string.Empty;
}
