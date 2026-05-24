using System.ComponentModel.DataAnnotations;

namespace WebApplication3.Models;

public class Demo
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "Title")]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Demo Date")]
    public DateTime DemoDate { get; set; } = DateTime.Today;

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
}
