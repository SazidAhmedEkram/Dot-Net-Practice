using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Course_and_Section_Management_API.Model;


[Table("Section")]
public class Section
{
    [Key]
    [Required(ErrorMessage = "Secction id is required")]
    public Guid Id { get; set; }
    [Required(ErrorMessage = "Section name is required")]
    public string Name { get; set; }
    [Required(ErrorMessage = "Room numberis required")]
    public string Room { get; set; }
    [Required(ErrorMessage = "Class days are required")]
    public string Day { get; set; }
    [Required(ErrorMessage = "Course id is required")]
    
    
    // Foreign Key
    public Guid CourseId { get; set; }
    public Course Course { get; set; }
}