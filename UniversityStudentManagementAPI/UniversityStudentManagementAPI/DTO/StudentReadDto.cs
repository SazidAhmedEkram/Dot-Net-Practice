namespace UniversityStudentManagementAPI.DTO;

public class StudentReadDto
{
    public Guid Id { get; set; }

    public string Name { get; set; }

    public string Email { get; set; }
    
    public string Department { get; set; }
    
    public int? CreditCompleted { get; set; }
}