using BancoDePreguntas.Models;
using System.Text;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using BancoDePreguntas.Data;
using Microsoft.Extensions.Logging;
using System.Linq;
using System;

namespace BancoDePreguntas.Pages.CuentaUsuarios
{
    [AllowAnonymous]
    public class RegistroModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly ILogger<RegistroModel> _logger;

        public RegistroModel(AppDbContext context, ILogger<RegistroModel> logger)
        {
            _context = context;
            _logger = logger;
        }

        [BindProperty] public string Email { get; set; } = string.Empty;
        [BindProperty] public string Clave { get; set; } = string.Empty;
        public string Mensaje { get; set; } = string.Empty;

        public void OnGet() { }

        public IActionResult OnPost()
        {
            _logger.LogInformation("[Registro] OnPost called. Email='{email}'", Email);

            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Clave))
            {
                Mensaje = "Complete todos los campos.";
                _logger.LogInformation("[Registro] Campos incompletos.");
                return Page();
            }

            // 1) Verificar conexión a la BD
            try
            {
                var canConnect = _context.Database.CanConnect();
                _logger.LogInformation("[Registro] Database.CanConnect = {canConnect}", canConnect);
                if (!canConnect)
                {
                    Mensaje = "No se puede conectar a la base de datos. Revisá la cadena de conexión.";
                    return Page();
                }
            }
            catch (Exception exConn)
            {
                _logger.LogError(exConn, "[Registro] Error al intentar conectar a la DB");
                Mensaje = "Error al conectar a la base de datos: " + exConn.Message;
                return Page();
            }

            try
            {
                // 2) Verificar si existe (usa Usuarios - DbSet plural)
                var existe = _context.Usuario.Any(u => u.email == Email || u.email == Email);
                _logger.LogInformation("[Registro] Existe usuario? {existe}", existe);
                if (existe)
                {
                    Mensaje = "Ya existe una cuenta con ese correo.";
                    return Page();
                }

                // 3) Hash SHA256 (si ya usás SHA256 en login)
                string hashClave = Convert.ToBase64String(
                    SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(Clave))
                );

                var usuario = new Usuario
                {
                    email = Email,
                    clave = hashClave
                };

                _context.Usuario.Add(usuario);
                _logger.LogInformation("[Registro] Agregado al contexto, guardando...");

                var afectados = _context.SaveChanges();
                _logger.LogInformation("[Registro] SaveChanges devolvió {afectados}. Usuario id: {id}", afectados, usuario.id_Usuario);

                // 4) Verificar que quedó realmente guardado
                var check = _context.Usuario.FirstOrDefault(u => u.email == Email || u.email == Email);
                if (check == null)
                {
                    Mensaje = "No se guardó el usuario (post SaveChanges). Revisá logs.";
                    _logger.LogWarning("[Registro] Tras SaveChanges, no se encontró el usuario.");
                    return Page();
                }

                _logger.LogInformation("[Registro] Usuario guardado OK: {email}", check.email ?? check.email);
                return RedirectToPage("/CuentaUsuarios/Login");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[Registro] Excepción al registrar");
                Mensaje = "Error al registrar: " + ex.Message;
                return Page();
            }
        }
    }
}
