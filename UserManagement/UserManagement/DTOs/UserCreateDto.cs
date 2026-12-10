using System.ComponentModel.DataAnnotations;

namespace UserManagement.DTOs;

public class UserCreateDto
{
    [Required]
    public string Name { get; set; }
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Email is not valid")]
    public string Email { get; set; }
    [Required(ErrorMessage = "Password is required"), MinLength(6, ErrorMessage = "Password must have at least 6 characters")]
    public string Password { get; set; }
    public string Department { get; set; }
    public int? CreditCompleted { get; set; }
}