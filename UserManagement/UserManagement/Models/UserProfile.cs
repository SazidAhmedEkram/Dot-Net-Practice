using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserManagement.Models;

[Table("Profiles")]
public class UserProfile
{
    [Key]
    public Guid Id { get; set; } // Primary Key
    
    public string? FirstName { get; set; } = string.Empty;
    public string? LastName { get; set; } = string.Empty;
    public string? Address { get; set; } = string.Empty;
    public string? Phone { get; set; } = string.Empty;
    
    
    public Guid UserId { get; set; } // Foreign Key
    public User? User { get; set; }
}