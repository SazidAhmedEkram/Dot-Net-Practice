using System.ComponentModel.DataAnnotations;
using Course_and_Section_Management_API.Model;

namespace Course_and_Section_Management_API.DTO;

public class SectionCreateDto
{
    [Required(ErrorMessage = "Section name is required")]
    public string Name { get; set; }
    [Required(ErrorMessage = "Room numberis required")]
    public string Room { get; set; }
    [Required(ErrorMessage = "Class days are required")]
    public string Day { get; set; }
    [Required(ErrorMessage = "Course id is required")]
    public Guid CourseId { get; set; }
}