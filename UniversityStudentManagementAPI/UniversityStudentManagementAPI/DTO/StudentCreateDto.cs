using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace UniversityStudentManagementAPI.DTO;

[Index(nameof(Email), IsUnique = true)]

public class StudentCreateDto
{
    [Required(ErrorMessage ="This field is required")]
    public string Name { get; set; }
    
    [Required(ErrorMessage ="This field is required")]
    [EmailAddress(ErrorMessage = "Please provide a valid email address")]

    public string Email { get; set; }
    
    [Required(ErrorMessage ="This field is required")]
    public string Password { get; set; }
    
    [Required(ErrorMessage ="This field is required")]
    public string Department { get; set; }
    public int? CreditCompleted { get; set; }
}