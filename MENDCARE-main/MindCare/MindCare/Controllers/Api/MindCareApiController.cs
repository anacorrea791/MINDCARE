using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MindCare.Data;
using MindCare.Models;

namespace MindCare.Controllers.Api;

[ApiController]
[Authorize]
[Route("api")]
public sealed class MindCareApiController(ApplicationDbContext db) : ControllerBase
{
    private static readonly string[] AllowedMoods =
    [
        "Muito bem",
        "Bem",
        "Normal",
        "Um pouco desanimado",
        "Não estou em um bom dia"
    ];

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new InvalidOperationException("The authenticated user has no identifier.");

    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardResponse>> GetDashboard(CancellationToken cancellationToken)
    {
        var from = DateTime.UtcNow.Date.AddDays(-6);
        var moods = await db.CheckinHumor
            .AsNoTracking()
            .Where(item => item.UsuarioId == UserId && item.Data >= from)
            .OrderBy(item => item.Data)
            .Select(item => new MoodResponse(item.Id, item.Data, item.Humor, item.Comentario))
            .ToListAsync(cancellationToken);

        var goals = await db.Metas
            .AsNoTracking()
            .Where(item => item.UsuarioId == UserId)
            .Select(item => new GoalResponse(item.Id, item.Descricao, item.Status, item.DataFim))
            .ToListAsync(cancellationToken);

        return Ok(new DashboardResponse(
            moods,
            goals,
            moods.Count == 0 ? null : Math.Round(moods.Average(item => MoodScore(item.Mood)), 1),
            goals.Count(item => item.Status == "Concluída"),
            goals.Count));
    }

    [HttpGet("moods")]
    public async Task<ActionResult<IReadOnlyList<MoodResponse>>> GetMoods(CancellationToken cancellationToken)
    {
        var items = await db.CheckinHumor
            .AsNoTracking()
            .Where(item => item.UsuarioId == UserId)
            .OrderByDescending(item => item.Data)
            .Take(100)
            .Select(item => new MoodResponse(item.Id, item.Data, item.Humor, item.Comentario))
            .ToListAsync(cancellationToken);
        return Ok(items);
    }

    [HttpGet("moods/{id:long}")]
    public async Task<ActionResult<MoodResponse>> GetMood(long id, CancellationToken cancellationToken)
    {
        var item = await db.CheckinHumor
            .AsNoTracking()
            .Where(checkin => checkin.Id == id && checkin.UsuarioId == UserId)
            .Select(checkin => new MoodResponse(checkin.Id, checkin.Data, checkin.Humor, checkin.Comentario))
            .FirstOrDefaultAsync(cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost("moods")]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult<MoodResponse>> CreateMood(
        CreateMoodRequest request,
        CancellationToken cancellationToken)
    {
        if (!AllowedMoods.Contains(request.Mood, StringComparer.Ordinal))
        {
            ModelState.AddModelError(nameof(request.Mood), "Selecione uma opção de humor válida.");
            return ValidationProblem(ModelState);
        }

        var item = new CheckinHumor
        {
            UsuarioId = UserId,
            Data = DateTime.UtcNow,
            Humor = request.Mood,
            Comentario = request.Note?.Trim() ?? string.Empty
        };
        db.CheckinHumor.Add(item);
        await db.SaveChangesAsync(cancellationToken);

        var response = new MoodResponse(item.Id, item.Data, item.Humor, item.Comentario);
        return CreatedAtAction(nameof(GetMood), new { id = item.Id }, response);
    }

    [HttpGet("journal")]
    public async Task<ActionResult<IReadOnlyList<JournalResponse>>> GetJournal(CancellationToken cancellationToken)
    {
        var items = await db.DiarioPessoal
            .AsNoTracking()
            .Where(item => item.UsuarioId == UserId)
            .OrderByDescending(item => item.Data)
            .Take(100)
            .Select(item => new JournalResponse(item.Id, item.Data, item.Entrada))
            .ToListAsync(cancellationToken);
        return Ok(items);
    }

    [HttpGet("journal/{id:long}")]
    public async Task<ActionResult<JournalResponse>> GetJournalEntry(long id, CancellationToken cancellationToken)
    {
        var item = await db.DiarioPessoal
            .AsNoTracking()
            .Where(entry => entry.Id == id && entry.UsuarioId == UserId)
            .Select(entry => new JournalResponse(entry.Id, entry.Data, entry.Entrada))
            .FirstOrDefaultAsync(cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost("journal")]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult<JournalResponse>> CreateJournalEntry(
        CreateJournalRequest request,
        CancellationToken cancellationToken)
    {
        var item = new DiarioPessoal
        {
            UsuarioId = UserId,
            Data = DateTime.UtcNow,
            Entrada = request.Entry.Trim()
        };
        db.DiarioPessoal.Add(item);
        await db.SaveChangesAsync(cancellationToken);

        var response = new JournalResponse(item.Id, item.Data, item.Entrada);
        return CreatedAtAction(nameof(GetJournalEntry), new { id = item.Id }, response);
    }

    [HttpGet("goals")]
    public async Task<ActionResult<IReadOnlyList<GoalResponse>>> GetGoals(CancellationToken cancellationToken)
    {
        var items = await db.Metas
            .AsNoTracking()
            .Where(item => item.UsuarioId == UserId)
            .OrderBy(item => item.Status)
            .ThenBy(item => item.DataFim)
            .Select(item => new GoalResponse(item.Id, item.Descricao, item.Status, item.DataFim))
            .ToListAsync(cancellationToken);
        return Ok(items);
    }

    [HttpGet("goals/{id:long}")]
    public async Task<ActionResult<GoalResponse>> GetGoal(long id, CancellationToken cancellationToken)
    {
        var item = await db.Metas
            .AsNoTracking()
            .Where(goal => goal.Id == id && goal.UsuarioId == UserId)
            .Select(goal => new GoalResponse(goal.Id, goal.Descricao, goal.Status, goal.DataFim))
            .FirstOrDefaultAsync(cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost("goals")]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult<GoalResponse>> CreateGoal(
        CreateGoalRequest request,
        CancellationToken cancellationToken)
    {
        var item = new Metas
        {
            UsuarioId = UserId,
            Descricao = request.Description.Trim(),
            DataInicio = DateTime.UtcNow,
            DataFim = request.DueDate?.ToUniversalTime(),
            Status = "Em andamento"
        };
        db.Metas.Add(item);
        await db.SaveChangesAsync(cancellationToken);

        var response = new GoalResponse(item.Id, item.Descricao, item.Status, item.DataFim);
        return CreatedAtAction(nameof(GetGoal), new { id = item.Id }, response);
    }

    [HttpPut("goals/{id:long}/complete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CompleteGoal(long id, CancellationToken cancellationToken)
    {
        var item = await db.Metas
            .FirstOrDefaultAsync(goal => goal.Id == id && goal.UsuarioId == UserId, cancellationToken);
        if (item is null)
        {
            return NotFound();
        }

        item.Status = item.Status == "Concluída" ? "Em andamento" : "Concluída";
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private static int MoodScore(string mood) => mood switch
    {
        "Muito bem" => 5,
        "Bem" => 4,
        "Normal" => 3,
        "Um pouco desanimado" => 2,
        _ => 1
    };

    public sealed record CreateMoodRequest(
        [Required, StringLength(30)] string Mood,
        [StringLength(500)] string? Note);

    public sealed record CreateJournalRequest(
        [Required, StringLength(5000, MinimumLength = 1)] string Entry);

    public sealed record CreateGoalRequest(
        [Required, StringLength(160, MinimumLength = 2)] string Description,
        DateTime? DueDate);

    public sealed record MoodResponse(long Id, DateTime Date, string Mood, string Note);
    public sealed record JournalResponse(long Id, DateTime Date, string Entry);
    public sealed record GoalResponse(long Id, string Description, string Status, DateTime? DueDate);
    public sealed record DashboardResponse(
        IReadOnlyList<MoodResponse> RecentMoods,
        IReadOnlyList<GoalResponse> Goals,
        double? AverageMood,
        int CompletedGoals,
        int TotalGoals);
}
