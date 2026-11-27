using System.ComponentModel.DataAnnotations;

namespace MindCare.Models
{
    public class DiarioPessoal
    {
        public long Id { get; set; }
        public string UsuarioId { get; set; } = string.Empty;
        public DateTime Data { get; set; }
        [Required, StringLength(5000)]
        public string Entrada { get; set; } = string.Empty;

        public Usuario Usuario { get; set; } = null!;
    }
}