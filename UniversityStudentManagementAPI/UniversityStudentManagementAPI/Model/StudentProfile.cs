using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UniversityStudentManagementAPI.Model;

[Table("StudentsProfile")]

public class StudentProfile
{
    public Guid Id { get; set; }

    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Address { get; set; }
    public string Phone { get; set; }
    
    
    public Guid StudentId { get; set; }
    public Student Student { get; set; }

}