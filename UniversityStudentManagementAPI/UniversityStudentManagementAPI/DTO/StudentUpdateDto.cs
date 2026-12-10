using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace UniversityStudentManagementAPI.DTO;

public class StudentUpdateDto
{
    public string? Name { get; set; }
    [EmailAddress(ErrorMessage = "Please provide a valid email address")]
    public string? Email { get; set; }
    public string? Password { get; set; }
    public string? Department { get; set; }
    public int? CreditCompleted { get; set; }
}