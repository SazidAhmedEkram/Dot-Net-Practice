using System.ComponentModel.DataAnnotations;

namespace Course_and_Section_Management_API.DTO;

public class CourseReadDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public String CourseCode { get; set; }
    public String Type { get; set; }
    public int Credit { get; set; }
    public String SemesterId { get; set; }
}