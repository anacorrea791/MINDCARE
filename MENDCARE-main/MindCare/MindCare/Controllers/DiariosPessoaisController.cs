using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MindCare.Data;
using MindCare.Models;

namespace MindCare.Controllers;

[Authorize]
public sealed class DiariosPessoaisController(ApplicationDbContext db) : Controller
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new InvalidOperationException("The authenticated user has no identifier.");

    public async Task<IActionResult> Index() =>
        View(await db.DiarioPessoal.Where(item => item.UsuarioId == UserId).OrderByDescending(item => item.Data).ToListAsync());

    public async Task<IActionResult> Details(long? id)
    {
        if (id is null) return NotFound();
        var item = await db.DiarioPessoal.FirstOrDefaultAsync(entry => entry.Id == id && entry.UsuarioId == UserId);
        return item is null ? NotFound() : View(item);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Entrada")] DiarioPessoal item)
    {
        if (!ModelState.IsValid) return View(item);
        item.UsuarioId = UserId;
        item.Data = DateTime.UtcNow;
        db.DiarioPessoal.Add(item);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(long? id)
    {
        if (id is null) return NotFound();
        var item = await db.DiarioPessoal.FirstOrDefaultAsync(entry => entry.Id == id && entry.UsuarioId == UserId);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, [Bind("Id,Entrada")] DiarioPessoal input)
    {
        if (id != input.Id) return NotFound();
        if (!ModelState.IsValid) return View(input);

        var item = await db.DiarioPessoal.FirstOrDefaultAsync(entry => entry.Id == id && entry.UsuarioId == UserId);
        if (item is null) return NotFound();
        item.Entrada = input.Entrada;
        item.Data = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(long? id)
    {
        if (id is null) return NotFound();
        var item = await db.DiarioPessoal.FirstOrDefaultAsync(entry => entry.Id == id && entry.UsuarioId == UserId);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var item = await db.DiarioPessoal.FirstOrDefaultAsync(entry => entry.Id == id && entry.UsuarioId == UserId);
        if (item is null) return NotFound();
        db.DiarioPessoal.Remove(item);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
