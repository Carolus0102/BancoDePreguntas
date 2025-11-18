using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BancoDePreguntas.Data;
using BancoDePreguntas.Models;

namespace BancoDePreguntas.Pages.Preguntas
{
    public class DeleteModel : PageModel
    {
        private readonly BancoDePreguntas.Data.AppDbContext _context;

        public DeleteModel(BancoDePreguntas.Data.AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ListaPreguntas ListaPreguntas { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var listapreguntas = await _context.ListaPreguntas.FirstOrDefaultAsync(m => m.PreguntaId == id);

            if (listapreguntas == null)
            {
                return NotFound();
            }
            else
            {
                ListaPreguntas = listapreguntas;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var listapreguntas = await _context.ListaPreguntas.FindAsync(id);
            if (listapreguntas != null)
            {
                ListaPreguntas = listapreguntas;
                _context.ListaPreguntas.Remove(ListaPreguntas);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
