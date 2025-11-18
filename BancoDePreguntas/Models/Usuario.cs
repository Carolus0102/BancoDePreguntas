using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BancoDePreguntas.Models
{
    public class Usuario
    {
        [Key]
        public int id_Usuario { get; set; }
        public string email { get; set; } = string.Empty;
        public string clave { get; set; } = string.Empty;
    }
}
