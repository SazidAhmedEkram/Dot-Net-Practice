using UniversityStudentManagementAPI.Model;

namespace UniversityStudentManagementAPI.DTO;

public class StudentProfileCreateDto
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Address { get; set; }
    public string Phone { get; set; }
    public Guid StudentId { get; set; }
}