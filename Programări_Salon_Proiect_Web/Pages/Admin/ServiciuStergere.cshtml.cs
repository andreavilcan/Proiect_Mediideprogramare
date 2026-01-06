using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Programări_Salon_Proiect_Data.Data;
using Programări_Salon_Proiect_Data.Models;

namespace Programări_Salon_Proiect_Web.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class ServiciuStergeModel : PageModel
    {
        private readonly SalonDbContext _context;

        public ServiciuStergeModel(SalonDbContext context)
        {
            _context = context;
        }

        public Service? Serviciu { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Serviciu = await _context.Services.FindAsync(id);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var s = await _context.Services.FindAsync(id);
            if (s != null)
            {
                _context.Services.Remove(s);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("/Admin/Servicii");
        }
    }
}