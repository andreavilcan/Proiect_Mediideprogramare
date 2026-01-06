using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Programări_Salon_Proiect_Data.Data;
using Programări_Salon_Proiect_Data.Models;

namespace Programări_Salon_Proiect_Web.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class ProgramariModel : PageModel
    {
        private readonly SalonDbContext _context;

        public ProgramariModel(SalonDbContext context)
        {
            _context = context;
        }

        public List<Programare> Programari { get; set; } = new();

        public async Task OnGetAsync()
        {
            Programari = await _context.Programari
                .Include(p => p.Client)
                .Include(p => p.Service)
                .OrderByDescending(p => p.DataOra)
                .ToListAsync();
        }
    }
}