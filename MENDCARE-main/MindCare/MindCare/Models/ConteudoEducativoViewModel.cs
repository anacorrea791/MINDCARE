namespace MindCare.Models;

public sealed record ConteudoEducativoViewModel(
    string Slug,
    string Categoria,
    string Titulo,
    string Icone,
    string Introducao,
    IReadOnlyList<ConteudoEducativoSecaoViewModel> Secoes,
    string PerguntaReflexao);

public sealed record ConteudoEducativoSecaoViewModel(
    string Titulo,
    string Texto,
    IReadOnlyList<string> Sugestoes);
