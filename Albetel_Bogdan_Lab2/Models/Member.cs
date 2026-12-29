using System.ComponentModel.DataAnnotations;

namespace Albetel_Bogdan_Lab2.Models;

public class Member
{
    public int ID { get; set; }
    [Display(Name = "First Name"), StringLength(100)] public string? FirstName { get; set; }
    [Display(Name = "Last Name"), StringLength(100)] public string? LastName { get; set; }
    [Display(Name = "Address"), StringLength(250)] public string? Address { get; set; }
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Phone] public string? Phone { get; set; }
    [Display(Name = "Full Name")] public string FullName => $"{FirstName} {LastName}".Trim();
    public ICollection<Borrowing> Borrowings { get; set; } = [];
}
