using Albetel_Bogdan_Lab2.Data; using Albetel_Bogdan_Lab2.Models; using Microsoft.AspNetCore.Mvc.RazorPages; using Microsoft.EntityFrameworkCore;
namespace Albetel_Bogdan_Lab2.Pages.Members; public class IndexModel(Albetel_Bogdan_Lab2Context db):PageModel { public List<Member> Items {get;set;}=[]; public async Task OnGetAsync()=>Items=await db.Member.OrderBy(x=>x.LastName).ToListAsync(); }
