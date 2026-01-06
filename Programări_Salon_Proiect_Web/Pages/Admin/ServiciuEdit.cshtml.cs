using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Programări_Salon_Proiect_Data.Data;

namespace Programări_Salon_Proiect_Web.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class ServiciuEditModel : PageModel
    {
        private readonly SalonDbContext _context;

        public ServiciuEditModel(SalonDbContext context)
        {
            _context = context;
        }

        public class InputModel
        {
            public int Id { get; set; }

            [Required(ErrorMessage = "Numele este obligatoriu.")]
            public string Nume { get; set; } = string.Empty;

            [Range(0, 10000, ErrorMessage = "Preț invalid.")]
            public decimal Pret { get; set; }

            [Range(1, 600, ErrorMessage = "Durata trebuie să fie între 1 și 600 minute.")]
            public int DurataMinute { get; set; }
        }

        [BindProperty]
        public InputModel? Input { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var s = await _context.Services.FindAsync(id);
            if (s == null) return Page();

            Input = new InputModel
            {
                Id = s.Id,
                Nume = s.Nume,
                Pret = s.Pret,
                DurataMinute = s.DurataMinute
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Input == null) return Page();
            if (!ModelState.IsValid) return Page();

            var s = await _context.Services.FindAsync(Input.Id);
            if (s == null) return Page();

            s.Nume = Input.Nume;
            s.Pret = Input.Pret;
            s.DurataMinute = Input.DurataMinute;

            await _context.SaveChangesAsync();
            return RedirectToPage("/Admin/Servicii");
        }
    }
}