using System.ComponentModel.DataAnnotations;

namespace Course_and_Section_Management_API.DTO;

public class AdminLogin
{
    [Required]
    public String Email { get; set; }
    [Required]
    public String Password { get; set; }
}