using System.ComponentModel.DataAnnotations;

namespace Albetel_Bogdan_Lab2.Models;

public class Member
{
    public int ID { get; set; }
    [Display(Name = "First Name"), RegularExpression(@"^[A-Z]+[a-zA-Z\s-]*$", ErrorMessage = "Prenumele trebuie sa inceapa cu majuscula."), StringLength(30, MinimumLength = 3)] public string? FirstName { get; set; }
    [Display(Name = "Last Name"), RegularExpression(@"^[A-Z]+[a-z\s]*$"), StringLength(30, MinimumLength = 3)] public string? LastName { get; set; }
    [Display(Name = "Address"), StringLength(70)] public string? Address { get; set; }
    [Required, EmailAddress] public string Email { get; set; } = "";
    [RegularExpression(@"^0([0-9]{3})[-. ]?([0-9]{3})[-. ]?([0-9]{3})$", ErrorMessage = "Telefonul trebuie sa fie de forma 0722-123-123.")] public string? Phone { get; set; }
    [Display(Name = "Full Name")] public string FullName => $"{FirstName} {LastName}".Trim();
    public ICollection<Borrowing> Borrowings { get; set; } = [];
}
