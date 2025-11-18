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
    public class DetailsModel : PageModel
    {
        private readonly BancoDePreguntas.Data.AppDbContext _context;

        public DetailsModel(BancoDePreguntas.Data.AppDbContext context)
        {
            _context = context;
        }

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
    }
}
