# MindCare

Aplicação web responsiva para autocuidado, construída com ASP.NET Core MVC, API REST, ASP.NET Core Identity e SQLite. A interface foi inspirada no protótipo enviado e se adapta a desktop e celular.

## Instalar no celular ou computador

O MindCare também pode ser instalado como PWA usando o navegador, sem precisar publicar um aplicativo nativo:

- **Android/Chrome:** abra o site em HTTPS e escolha “Instalar app” ou “Adicionar à tela inicial”. O botão “Instalar app” também aparece quando o navegador oferece suporte.
- **iPhone/iPad:** abra o site no Safari, toque em Compartilhar e escolha “Adicionar à Tela de Início”.
- **Computador:** em um navegador compatível, use o botão de instalação na página ou a opção “Instalar MindCare” no menu do navegador.

Para instalar em dispositivos reais, o site deve estar publicado em um endereço HTTPS. `localhost` também é aceito para desenvolvimento. Sem conexão, o app mostra uma página offline simples; diário, humor, metas e outros dados pessoais não são armazenados em cache.

## Executar localmente

Requer o .NET SDK 10.

```bash
dotnet restore
dotnet run --project MindCare/MindCare.csproj
```

Na primeira execução, as migrações criam o arquivo local `mindcare.db`. Crie uma conta ou entre para salvar check-ins, anotações e metas. Os registros ficam associados à conta autenticada.

## Publicar na Vercel

A aplicação pode ser publicada pelo runtime de contêiner da Vercel (beta). O `vercel.json` da raiz encaminha as rotas para o contêiner Docker em `MENDCARE-main/MindCare/MindCare`.

Configure estas variáveis no projeto Vercel, em Production e Preview:

- `Database__Provider`: `Postgres`
- `DATABASE_URL`: URL PostgreSQL fornecida pela integração Neon e mantida como variável secreta pela Vercel. O app converte a URL para o formato Npgsql e exige SSL.

O contêiner cria as tabelas do PostgreSQL na inicialização inicial. O SQLite local continua usando as migrações existentes. Como o esquema PostgreSQL inicial é criado com `EnsureCreated`, futuras alterações no modelo exigem uma estratégia de migração PostgreSQL antes de serem publicadas.

## API

As rotas de dados exigem autenticação. Para requisições `POST` e `PUT`, envie também o token antifalsificação recebido pela página no cabeçalho `RequestVerificationToken`.

| Método | Rota | Descrição |
|---|---|---|
| `GET` | `/api/dashboard` | Resumo da semana, humor médio e metas |
| `GET` / `POST` | `/api/moods` | Consultar ou salvar check-ins de humor |
| `GET` | `/api/moods/{id}` | Consultar um check-in próprio |
| `GET` / `POST` | `/api/journal` | Consultar ou salvar entradas do diário |
| `GET` | `/api/journal/{id}` | Consultar uma anotação própria |
| `GET` / `POST` | `/api/goals` | Consultar ou criar metas |
| `GET` | `/api/goals/{id}` | Consultar uma meta própria |
| `PUT` | `/api/goals/{id}/complete` | Alternar conclusão de uma meta |

Exemplo de check-in:

```json
{
  "mood": "Bem",
  "note": "Fiz uma pausa para caminhar."
}
```

O conteúdo educativo é informativo e não substitui orientação de um profissional de saúde.

## Conteúdos educativos

Os cartões da seção “Conteúdos educativos” abrem páginas próprias com explicações e sugestões para autocuidado, sono, sentimentos e equilíbrio. As páginas ficam disponíveis em `/conteudos-educativos/{slug}` e têm um link para retornar à lista.
