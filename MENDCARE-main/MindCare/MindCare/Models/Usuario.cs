using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace MindCare.Models
{
    public class Usuario : IdentityUser
    {
        [Required, StringLength(100)]
        public string Nome { get; set; } = string.Empty;
        public DateTime? DataNascimento { get; set; }
        [StringLength(40)]
        public string? Genero { get; set; }
    }
}
