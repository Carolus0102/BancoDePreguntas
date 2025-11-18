using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using BancoDePreguntas.Data;
using BancoDePreguntas.Models;

namespace BancoDePreguntas.Pages.Preguntas
{
    public class CreateModel : PageModel
    {
        private readonly BancoDePreguntas.Data.AppDbContext _context;

        public CreateModel(BancoDePreguntas.Data.AppDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public ListaPreguntas ListaPreguntas { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.ListaPreguntas.Add(ListaPreguntas);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
