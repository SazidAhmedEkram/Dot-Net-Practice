namespace Course_and_Section_Management_API.DTO;

public class SectionReadDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Room { get; set; }
    public string Day { get; set; }
    public String CourseId { get; set; }
}