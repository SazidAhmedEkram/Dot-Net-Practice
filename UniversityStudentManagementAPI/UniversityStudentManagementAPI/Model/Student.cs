using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace UniversityStudentManagementAPI.Model;

[Index(nameof(Email), IsUnique = true)]
[Table("Students")]
public class Student
{
    public Guid Id { get; set; }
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