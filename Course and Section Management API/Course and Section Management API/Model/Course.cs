using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Course_and_Section_Management_API.Model;

[Table("Course")]
public class Course
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; set; }
    [Required(ErrorMessage = "Course name is required")]
    public string Name { get; set; }
    [Required(ErrorMessage = "Course code is required")]
    public String CourseCode { get; set; }
    [Required(ErrorMessage = "Course type is required")]
    public String Type { get; set; }
    [Required(ErrorMessage = "Course credit is required")]
    public int Credit { get; set; }
    [Required(ErrorMessage = "Semester Id is required")]
    public String SemesterId { get; set; }

    public ICollection<Section> Sections { get; set; } = new List<Section>();
}