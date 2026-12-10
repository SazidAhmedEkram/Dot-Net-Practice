using System.ComponentModel.DataAnnotations;

namespace UserManagement.DTOs;

public class UserUpdateDto
{
    public string? Name { get; set; }
    [EmailAddress(ErrorMessage = "Email is not valid")]
    public string? Email { get; set; }
    //public string? Password { get; set; }  // pass changes should be handled separately
    public string? Department { get; set; }
    public int? CreditCompleted { get; set; }
}