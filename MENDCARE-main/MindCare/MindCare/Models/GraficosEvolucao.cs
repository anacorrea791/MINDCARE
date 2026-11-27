namespace MindCare.Models
{
    public class GraficosEvolucao
    {
        public long Id { get; set; }
        public string UsuarioId { get; set; } = string.Empty;
        public string TipoGrafico { get; set; } = string.Empty;
        public string Dados { get; set; } = string.Empty;

        public Usuario Usuario { get; set; } = null!;
    }
}