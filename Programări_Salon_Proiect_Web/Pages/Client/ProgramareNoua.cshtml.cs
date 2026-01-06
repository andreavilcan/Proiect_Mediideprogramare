using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Programări_Salon_Proiect_Data.Data;
using Programări_Salon_Proiect_Data.Models;

namespace Programări_Salon_Proiect_Web.Pages.Client
{
    [Authorize(Roles = "Client")]
    public class ProgramareNouaModel : PageModel
    {
        private readonly SalonDbContext _salonContext;
        public ProgramareNouaModel(SalonDbContext context)
        {
            _salonContext = context;
        }

        public List<Service> Servicii { get; set; } = new();

        [BindProperty]
        public Programare Programare { get; set; } = new();

        public async Task OnGetAsync()
        {
            Servicii = await _salonContext.Services
                .OrderBy(s => s.Id)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Servicii = await _salonContext.Services
                .OrderBy(s => s.Id)
                .ToListAsync();

            if (!ModelState.IsValid)
                return Page();
            var email = User.Identity?.Name;

            var client = await _salonContext.Clients
                .FirstOrDefaultAsync(c => c.Email == email);

            if (client == null)
            {
                ModelState.AddModelError(string.Empty, "Nu există Client asociat acestui cont. Reîncearcă înregistrarea.");
                await _salonContext.SaveChangesAsync();
                return RedirectToPage("/Client/ProgramarileMele");
            }

            Programare.ClientId = client.Id;
            _salonContext.Programari.Add(Programare);
            await _salonContext.SaveChangesAsync();

            return RedirectToPage("/Client/ProgramarileMele");
        }
    }
}