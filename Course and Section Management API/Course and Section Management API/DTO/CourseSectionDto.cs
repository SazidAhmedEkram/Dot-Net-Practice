using Course_and_Section_Management_API.Model;

namespace Course_and_Section_Management_API.DTO;

public class CourseSectionDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public String CourseCode { get; set; }
    public String Type { get; set; }
    public int Credit { get; set; }
    public String SemesterId { get; set; }
    
    // One course has multiple sections
    public List<Section> Sections { get; set; }
    
}