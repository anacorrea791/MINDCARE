using System.ComponentModel.DataAnnotations;

namespace MindCare.Models
{
    public class Metas
    {
        public long Id { get; set; }
        public string UsuarioId { get; set; } = string.Empty;
        [Required, StringLength(160)]
        public string Descricao { get; set; } = string.Empty;
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFim { get; set; }
        [Required, StringLength(30)]
        public string Status { get; set; } = "Em andamento";

        public Usuario Usuario { get; set; } = null!;
    }
}