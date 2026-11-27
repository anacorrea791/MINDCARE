using System.ComponentModel.DataAnnotations;

namespace MindCare.Models
{
    public class CheckinHumor
    {
        public long Id { get; set; }
        public string UsuarioId { get; set; } = string.Empty;
        public DateTime Data { get; set; }
        [Required, StringLength(30)]
        public string Humor { get; set; } = string.Empty;
        [StringLength(500)]
        public string Comentario { get; set; } = string.Empty;

        public Usuario Usuario { get; set; } = null!;
    }
}
