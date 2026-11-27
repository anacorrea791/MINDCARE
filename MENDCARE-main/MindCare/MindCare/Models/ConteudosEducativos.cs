using System;

namespace MindCare.Models
{
    public class ConteudosEducativos
    {
        public long Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Conteudo { get; set; } = string.Empty;
        public DateTime? DataPublicacao { get; set; }
    }
}