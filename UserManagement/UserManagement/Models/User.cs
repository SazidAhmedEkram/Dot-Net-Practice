using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace UserManagement.Models;

[Table("Users")]
[Index(nameof(Email), IsUnique = true)]
public class User
{
    public Guid Id { get; set; }
    [Required] // This is called data annotations
    public string Name { get; set; } = string.Empty;
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Email is not valid")]
    public string Email { get; set; } =  string.Empty;
    
    [Required(ErrorMessage = "Password is required")]
    public string Password { get; set; } = string.Empty;
    [Required]
    public string Department { get; set; } =  string.Empty;
    public int? CreditCompleted { get; set; }
    
    
    public UserProfile? Profile { get; set; }
}