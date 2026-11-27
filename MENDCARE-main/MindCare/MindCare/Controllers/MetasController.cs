using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MindCare.Data;
using MindCare.Models;

namespace MindCare.Controllers;

[Authorize]
public sealed class MetasController(ApplicationDbContext db) : Controller
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new InvalidOperationException("The authenticated user has no identifier.");

    public async Task<IActionResult> Index() =>
        View(await db.Metas.Where(item => item.UsuarioId == UserId).OrderBy(item => item.DataFim).ToListAsync());

    public async Task<IActionResult> Details(long? id)
    {
        if (id is null) return NotFound();
        var item = await db.Metas.FirstOrDefaultAsync(goal => goal.Id == id && goal.UsuarioId == UserId);
        return item is null ? NotFound() : View(item);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Descricao,DataFim")] Metas item)
    {
        if (!ModelState.IsValid) return View(item);
        item.UsuarioId = UserId;
        item.DataInicio = DateTime.UtcNow;
        item.Status = "Em andamento";
        db.Metas.Add(item);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(long? id)
    {
        if (id is null) return NotFound();
        var item = await db.Metas.FirstOrDefaultAsync(goal => goal.Id == id && goal.UsuarioId == UserId);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, [Bind("Id,Descricao,DataFim,Status")] Metas input)
    {
        if (id != input.Id) return NotFound();
        if (input.Status is not ("Em andamento" or "Concluída"))
        {
            ModelState.AddModelError(nameof(input.Status), "Selecione um status válido.");
        }
        if (!ModelState.IsValid) return View(input);

        var item = await db.Metas.FirstOrDefaultAsync(goal => goal.Id == id && goal.UsuarioId == UserId);
        if (item is null) return NotFound();
        item.Descricao = input.Descricao;
        item.DataFim = input.DataFim;
        item.Status = input.Status;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(long? id)
    {
        if (id is null) return NotFound();
        var item = await db.Metas.FirstOrDefaultAsync(goal => goal.Id == id && goal.UsuarioId == UserId);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var item = await db.Metas.FirstOrDefaultAsync(goal => goal.Id == id && goal.UsuarioId == UserId);
        if (item is null) return NotFound();
        db.Metas.Remove(item);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
