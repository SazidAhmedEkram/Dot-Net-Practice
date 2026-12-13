using System.ComponentModel.DataAnnotations;

namespace Course_and_Section_Management_API.DTO;

public class CourseCreateDto
{
    public string Name { get; set; }
    [Required(ErrorMessage = "Course code is required")]
    public String CourseCode { get; set; }
    [Required(ErrorMessage = "Course type is required")]
    public String Type { get; set; }
    [Required(ErrorMessage = "Course credit is required")]
    public int Credit { get; set; }
    [Required(ErrorMessage = "Semester Id is required")]
    public String SemesterId { get; set; }
}