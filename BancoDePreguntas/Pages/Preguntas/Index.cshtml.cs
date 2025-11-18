using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BancoDePreguntas.Data;
using BancoDePreguntas.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BancoDePreguntas.Pages.Preguntas
{
    public class IndexModel : PageModel
    {
        private readonly BancoDePreguntas.Data.AppDbContext _context;

        public IndexModel(BancoDePreguntas.Data.AppDbContext context)
        {
            _context = context;
        }
        public IList<ListaPreguntas> ListaPreguntas { get; set; } = default!;

        [BindProperty(SupportsGet = true)]
        public int? buscarUnidad { get; set; }
        public SelectList? unidad { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? subUnidad { get; set; }


        public async Task OnGetAsync()
        {
            var preguntas = from p in _context.ListaPreguntas select p;
            if (buscarUnidad.HasValue)
            {
                preguntas = preguntas.Where(p => p.Unidad == buscarUnidad.Value);
            }
            if (!string.IsNullOrEmpty(subUnidad))
            {
                preguntas = preguntas.Where(p => p.SubUnidad == subUnidad);
            }

            ListaPreguntas = await preguntas.ToListAsync();
        }
    }
}
