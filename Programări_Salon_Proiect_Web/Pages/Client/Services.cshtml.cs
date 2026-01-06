using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Programări_Salon_Proiect_Data.Data;
using Programări_Salon_Proiect_Data.Models;

namespace Programări_Salon_Proiect_Web.Pages.Client
{
    [Authorize(Roles = "Client")]
    public class ServicesModel : PageModel
    {
        private readonly SalonDbContext _context;

        public ServicesModel(SalonDbContext context)
        {
            _context = context;
        }

        public List<Service> Servicii { get; set; } = new();

        public async Task OnGetAsync()
        {
            Servicii = await _context.Services
                .OrderBy(s => s.Nume)
                .ToListAsync();
        }
    }
}