using BancoDePreguntas.Models;
using Microsoft.EntityFrameworkCore;

namespace BancoDePreguntas.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        public DbSet<Usuario> Usuario { get; set; }
        public DbSet<ListaPreguntas> ListaPreguntas{ get; set; }
    }
}
