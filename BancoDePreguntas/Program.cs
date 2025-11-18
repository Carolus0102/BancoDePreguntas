using BancoDePreguntas.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

// DB
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Razor Pages + reglas de autorización:
// - Todo el sitio requiere estar logueado
// - Excepto las páginas de CuentaUsuarios (Login/Registro/Logout)
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/");                  // protege todo
    options.Conventions.AllowAnonymousToFolder("/CuentaUsuarios"); // deja públicas Login/Registro/Logout
});

// Autenticación con cookies
builder.Services.AddAuthentication("CookieAuth")
    .AddCookie("CookieAuth", opt =>
    {
        opt.LoginPath = "/CuentaUsuarios/Login";   // a dónde te manda si no estás logueado
        opt.LogoutPath = "/CuentaUsuarios/Logout";
        opt.AccessDeniedPath = "/CuentaUsuarios/Login";
    });

builder.Services.AddAuthorization();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

// Que "/" mande al Login
app.MapGet("/", ctx =>
{
    ctx.Response.Redirect("/CuentaUsuarios/Login");
    return Task.CompletedTask;
});

app.Run();
