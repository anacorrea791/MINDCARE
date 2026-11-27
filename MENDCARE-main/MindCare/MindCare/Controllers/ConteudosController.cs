using Microsoft.AspNetCore.Mvc;
using MindCare.Models;

namespace MindCare.Controllers;

[Route("conteudos-educativos")]
public sealed class ConteudosController : Controller
{
    private static readonly IReadOnlyDictionary<string, ConteudoEducativoViewModel> Conteudos =
        new Dictionary<string, ConteudoEducativoViewModel>(StringComparer.OrdinalIgnoreCase)
        {
            ["autocuidado"] = new(
                "autocuidado",
                "Autocuidado",
                "Pequenos cuidados no dia a dia",
                "✿",
                "Autocuidado não precisa ser uma grande mudança nem uma lista de tarefas. É perceber suas necessidades e escolher, quando possível, uma atitude gentil consigo.",
                [
                    new(
                        "O que significa se cuidar?",
                        "Cuidar de si pode envolver descanso, alimentação, movimento, lazer, limites e relações de apoio. Cada pessoa tem necessidades diferentes, e elas também mudam de um dia para o outro.",
                        ["Faça uma pausa breve entre atividades.", "Reserve alguns minutos para algo que lhe dá prazer.", "Peça ajuda quando uma tarefa estiver pesada."]),
                    new(
                        "Comece pelo que é possível",
                        "Quando a energia está baixa, metas grandes podem parecer distantes. Escolha um gesto pequeno e realista; até beber água, abrir a janela ou mandar uma mensagem para alguém de confiança pode ser um começo.",
                        ["Pergunte a si: do que preciso neste momento?", "Escolha uma ação que caiba no seu dia de hoje.", "Se não der para fazer agora, tente novamente em outro momento."]),
                    new(
                        "Gentileza sem cobrança",
                        "Autocuidado não é uma obrigação nem precisa ser perfeito. Descansar também pode ser produtivo, e adaptar seus planos é uma forma de respeitar seus limites.",
                        [])
                ],
                "Qual é um pequeno gesto de cuidado que parece possível para você hoje?"),
            ["sono"] = new(
                "sono",
                "Qualidade do sono",
                "Preparando-se para descansar",
                "☾",
                "O descanso pode ser influenciado por muitos fatores, e nem sempre conseguimos dormir como gostaríamos. Uma rotina tranquila pode ajudar algumas pessoas a desacelerar, sem garantia de resultado imediato.",
                [
                    new(
                        "Um ritmo mais regular",
                        "Se for possível, tente manter horários parecidos para dormir e acordar. A regularidade pode ajudar o corpo a reconhecer os momentos de atividade e de descanso.",
                        ["Escolha um horário de desaceleração que funcione na sua rotina.", "Diminua luzes e atividades estimulantes antes de deitar.", "Evite transformar o horário de dormir em uma cobrança."]),
                    new(
                        "Prepare o ambiente",
                        "Um espaço confortável, mais silencioso e com pouca luz pode favorecer o descanso. Faça mudanças apenas quando estiverem ao seu alcance.",
                        ["Deixe o quarto em uma temperatura confortável.", "Afaste notificações ou telas se isso ajudar você.", "Experimente uma atividade calma, como ler ou ouvir sons tranquilos."]),
                    new(
                        "Se o sono não vier",
                        "Às vezes, a preocupação com não dormir aumenta a tensão. Tente voltar a atenção para uma respiração tranquila ou para uma atividade relaxante, sem se culpar por estar acordado.",
                        ["Respire devagar, sem prender ou forçar o ar.", "Faça algo calmo por alguns minutos e volte quando sentir sono.", "Converse com um profissional de saúde se a dificuldade persistir ou afetar seu bem-estar."])
                ],
                "Que mudança pequena poderia deixar sua noite um pouco mais tranquila?"),
            ["sentimentos"] = new(
                "Saúde mental",
                "Entenda seus sentimentos",
                "Dar espaço ao que você sente",
                "♡",
                "Sentimentos fazem parte da experiência humana e podem trazer pistas sobre nossas necessidades. Não há emoções certas ou erradas: cada pessoa as vivencia de um jeito.",
                [
                    new(
                        "Perceba sem julgar",
                        "Tente notar o que está sentindo e em que situações isso aparece. Dar nome à emoção pode ajudar a organizar os pensamentos, mas você não precisa encontrar uma explicação perfeita.",
                        ["Faça uma pausa e observe como está seu corpo.", "Experimente completar: “agora estou me sentindo…”.", "Lembre que um sentimento não define quem você é."]),
                    new(
                        "Reconheça suas necessidades",
                        "Às vezes, sentimentos como irritação, tristeza ou ansiedade aparecem junto a cansaço, excesso de tarefas, mudanças ou necessidade de apoio. Investigar com curiosidade pode ajudar a perceber o que você precisa.",
                        ["Pergunte a si se precisa de descanso, espaço ou companhia.", "Anote pensamentos se isso ajudar a clarear o momento.", "Converse com alguém de confiança, se sentir vontade."]),
                    new(
                        "Quando buscar apoio",
                        "Se o sofrimento estiver intenso, persistente ou dificultando suas atividades, procurar um profissional de saúde pode ser um passo importante. Pedir apoio é uma atitude de cuidado.",
                        ["Considere conversar com um profissional de saúde.", "Compartilhe com alguém de confiança como você está.", "Em uma emergência, procure o serviço de urgência da sua região."])
                ],
                "Se pudesse acolher o que está sentindo sem se julgar, o que diria a si?"),
            ["equilibrio"] = new(
                "Equilíbrio",
                "Um passo de cada vez",
                "Divida o que parece grande",
                "◌",
                "Quando existem muitas tarefas ou preocupações ao mesmo tempo, tudo pode parecer urgente. Dividir uma atividade em etapas menores pode tornar o próximo passo mais claro.",
                [
                    new(
                        "Escolha uma prioridade",
                        "Você não precisa resolver tudo de uma vez. Identifique o que realmente precisa de atenção agora e deixe o restante para outro momento, se puder.",
                        ["Anote tudo o que está ocupando sua mente.", "Escolha uma tarefa importante ou urgente para começar.", "Permita-se adiar o que não precisa ser resolvido hoje."]),
                    new(
                        "Transforme em etapas",
                        "Uma meta pequena e concreta costuma ser mais fácil de iniciar do que um objetivo amplo. Concentre-se no primeiro passo, não em terminar tudo.",
                        ["Troque “organizar tudo” por “guardar cinco objetos”.", "Defina um período curto para começar e faça uma pausa.", "Reconheça o esforço, mesmo que a tarefa fique incompleta."]),
                    new(
                        "Ajuste conforme necessário",
                        "Planos podem mudar. Se uma etapa ficou difícil, reduza-a ou escolha outro caminho. Flexibilidade não é fracasso: é responder ao que você precisa agora.",
                        ["Reavalie sua meta sem se criticar.", "Peça ajuda ou divida a tarefa com alguém.", "Celebre cada avanço que fizer sentido para você."])
                ],
                "Qual é o menor próximo passo que você poderia dar?"),
        };

    [HttpGet("{slug}")]
    public IActionResult Detalhes(string slug) =>
        Conteudos.TryGetValue(slug, out var conteudo) ? View(conteudo) : NotFound();
}
