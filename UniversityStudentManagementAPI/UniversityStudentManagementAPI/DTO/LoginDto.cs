using System.ComponentModel.DataAnnotations;

namespace UniversityStudentManagementAPI.DTO;

public class LoginDto
{
    [Required(ErrorMessage ="This field is required")]
    [EmailAddress(ErrorMessage = "Please provide a valid email address")]

    public string Email { get; set; }
    
    [Required(ErrorMessage ="This field is required")]
    public string Password { get; set; }
}