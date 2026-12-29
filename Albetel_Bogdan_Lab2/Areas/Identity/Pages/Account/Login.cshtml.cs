using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace Albetel_Bogdan_Lab2.Areas.Identity.Pages.Account;
public class LoginModel(SignInManager<IdentityUser> signInManager) : PageModel
{
    [BindProperty] public InputModel Input { get; set; } = new();
    public class InputModel { [Required, EmailAddress] public string Email { get; set; } = ""; [Required, DataType(DataType.Password)] public string Password { get; set; } = ""; }
    public async Task<IActionResult> OnPostAsync(string? returnUrl = null) { var result = await signInManager.PasswordSignInAsync(Input.Email, Input.Password, false, false); if (result.Succeeded) return LocalRedirect(returnUrl ?? Url.Content("~/")); ModelState.AddModelError("", "Invalid login."); return Page(); }
}
