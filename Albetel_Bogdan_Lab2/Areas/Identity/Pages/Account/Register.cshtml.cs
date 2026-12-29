using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace Albetel_Bogdan_Lab2.Areas.Identity.Pages.Account;
public class RegisterModel(UserManager<IdentityUser> users, SignInManager<IdentityUser> signInManager) : PageModel
{
    [BindProperty] public InputModel Input { get; set; } = new();
    public class InputModel { [Required, EmailAddress] public string Email { get; set; } = ""; [Required, DataType(DataType.Password)] public string Password { get; set; } = ""; [Compare("Password"), DataType(DataType.Password)] public string ConfirmPassword { get; set; } = ""; }
    public async Task<IActionResult> OnPostAsync() { if (!ModelState.IsValid) return Page(); var user = new IdentityUser { UserName = Input.Email, Email = Input.Email }; var result = await users.CreateAsync(user, Input.Password); if (result.Succeeded) { await users.AddToRoleAsync(user, "User"); await signInManager.SignInAsync(user, false); return RedirectToPage("/Index"); } foreach (var e in result.Errors) ModelState.AddModelError("", e.Description); return Page(); }
}
