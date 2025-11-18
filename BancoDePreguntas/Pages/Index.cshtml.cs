using BancoDePreguntas.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BancoDePreguntas.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public string Correo { get; set; } = string.Empty;

        [BindProperty]
        public string Clave { get; set; } = string.Empty;

        public string Mensaje { get; set; } = string.Empty;

        public void OnGet()
        {
        }

        public IActionResult OnPostLogin()
        {
            if (Correo == "admin@admin.com" && Clave == "1234")
            {
                Mensaje = "Inicio de sesión exitoso";
                // Podés redirigir a otra página si querés:
                return RedirectToPage("/Examenes/Index");
            }

            Mensaje = "Correo o contraseña incorrectos.";
            return Page();
        }
    }
}
