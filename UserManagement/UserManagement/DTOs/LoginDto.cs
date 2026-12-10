using System.ComponentModel.DataAnnotations;

namespace UserManagement.DTOs;

public class LoginDto
{
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Email is not valid")]
    public string Email { get; set; }
    [Required(ErrorMessage = "Password is required"), MinLength(6, ErrorMessage = "Password must have at least 6 characters")]
    public string Password { get; set; }
}