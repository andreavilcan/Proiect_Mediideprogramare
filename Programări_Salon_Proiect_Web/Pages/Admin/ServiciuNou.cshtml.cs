using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Programări_Salon_Proiect_Data.Data;
using Programări_Salon_Proiect_Data.Models;

namespace Programări_Salon_Proiect_Web.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class ServiciuNouModel : PageModel
    {
        private readonly SalonDbContext _context;

        public ServiciuNouModel(SalonDbContext context)
        {
            _context = context;
        }

        public class InputModel
        {
            [Required(ErrorMessage = "Numele este obligatoriu.")]
            public string Nume { get; set; } = string.Empty;

            [Range(0, 10000, ErrorMessage = "Preț invalid.")]
            public decimal Pret { get; set; }

            [Range(1, 600, ErrorMessage = "Durata trebuie să fie între 1 și 600 minute.")]
            public int DurataMinute { get; set; }
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var service = new Service
            {
                Nume = Input.Nume,
                Pret = Input.Pret,
                DurataMinute = Input.DurataMinute
            };

            _context.Services.Add(service);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Admin/Servicii");
        }
    }
}