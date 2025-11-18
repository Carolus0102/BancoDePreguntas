using BancoDePreguntas.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System;

namespace BancoDePreguntas.Pages.CuentaUsuarios
{
    public class LoginModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly ILogger<LoginModel> _logger;

        public LoginModel(AppDbContext context, ILogger<LoginModel> logger)
        {
            _context = context;
            _logger = logger;
        }

        [BindProperty] public string Email { get; set; } = string.Empty;
        [BindProperty] public string Clave { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            _logger.LogInformation("[Login] intento: {email}", Email);

            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Clave))
            {
                ErrorMessage = "Complete todos los campos.";
                return Page();
            }

            // --- DEBUG BYPASS opcional (temporal) ---
            // Si querés permitir acceso inmediato para probar la UI, descomenta la línea siguiente:
            // if (Email == "dev@local" && Clave == "1234") return RedirectToPage("/Preguntas/Index");
            // ------------------------------------------------

            try
            {
                // Calculamos el hash SHA256 (igual que en registro)
                string hashClave = Convert.ToBase64String(
                    SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(Clave))
                );

                // Buscamos por email ó correo (por si la columna en DB se llama "correo")
                var user = await _context.Usuario
                    .FirstOrDefaultAsync(u => (u.email == Email || u.email == Email) && u.clave == hashClave);

                if (user != null)
                {
                    _logger.LogInformation("[Login] usuario validado: {email}", Email);
                    // Redirigir a la página de gestión de preguntas; ajustá la ruta si la tuya es distinta
                    return RedirectToPage("/Preguntas/Index");
                    // si la ruta falla, como alternativa:
                    // return Redirect("/Preguntas/Index");
                }

                ErrorMessage = "Email o clave incorrectos.";
                _logger.LogInformation("[Login] credenciales inválidas para {email}", Email);
                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[Login] excepción al validar usuario");
                ErrorMessage = "Error interno al validar. Revisá Output/Logs.";
                return Page();
            }
        }
    }
}
