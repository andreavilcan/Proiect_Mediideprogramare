using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Programări_Salon_Proiect_Data.Data;
using Programări_Salon_Proiect_Data.Models;
using Microsoft.AspNetCore.Mvc;

namespace Programări_Salon_Proiect_Web.Pages.Client
{
    [Authorize(Roles = "Client")]
    public class ProgramarileMeleModel : PageModel
    {
        private readonly SalonDbContext _salonContext;
        private readonly UserManager<IdentityUser> _userManager;

        public ProgramarileMeleModel(SalonDbContext salonContext, UserManager<IdentityUser> userManager)
        {
            _salonContext = salonContext;
            _userManager = userManager;
        }

        public List<Programare> Programari { get; set; } = new();
        public string Mesaj { get; set; } = "";

        public async Task OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            var email = user?.Email;

            if (string.IsNullOrWhiteSpace(email))
            {
                Mesaj = "Nu pot determina email-ul utilizatorului logat.";
                return;
            }

            var client = await _salonContext.Clients
                .FirstOrDefaultAsync(c => c.Email == email);

            if (client == null)
            {
                Mesaj = "Nu există client asociat acestui cont (în tabelul Client).";
                return;
            }

            Programari = await _salonContext.Programari
                .Include(p => p.Service)
                .Where(p => p.ClientId == client.Id)
                .OrderByDescending(p => p.DataOra)
                .ToListAsync();
        }
        public async Task<IActionResult> OnPostStergeAsync(int id)
        {
            var programare = await _salonContext.Programari.FindAsync(id);
            if (programare == null)
                return NotFound();
            var email = User.Identity?.Name;

            var clientCurent = await _salonContext.Clients
                .FirstOrDefaultAsync(c => c.Email == email);

            if (clientCurent == null)
                return Forbid();

            if (programare.ClientId != clientCurent.Id)
                return Forbid();

            _salonContext.Programari.Remove(programare);
            await _salonContext.SaveChangesAsync();
            return RedirectToPage();
        }
    }
}