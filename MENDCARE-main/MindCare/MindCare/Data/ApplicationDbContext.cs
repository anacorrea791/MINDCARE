using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MindCare.Models;

namespace MindCare.Data
{
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<Usuario>(options)
{
    public DbSet<GraficosEvolucao> GraficosEvolucao { get; set; } = default!;
    public DbSet<Metas> Metas { get; set; } = default!;
    public DbSet<DiarioPessoal> DiarioPessoal { get; set; } = default!;
    public DbSet<CheckinHumor> CheckinHumor { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<CheckinHumor>()
            .HasOne(checkin => checkin.Usuario)
            .WithMany()
            .HasForeignKey(checkin => checkin.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Entity<DiarioPessoal>()
            .HasOne(diario => diario.Usuario)
            .WithMany()
            .HasForeignKey(diario => diario.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Entity<Metas>()
            .HasOne(meta => meta.Usuario)
            .WithMany()
            .HasForeignKey(meta => meta.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Entity<GraficosEvolucao>()
            .HasOne(grafico => grafico.Usuario)
            .WithMany()
            .HasForeignKey(grafico => grafico.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<CheckinHumor>().Property(checkin => checkin.Humor).HasMaxLength(30).IsRequired();
        builder.Entity<CheckinHumor>().Property(checkin => checkin.Comentario).HasMaxLength(500);
        builder.Entity<DiarioPessoal>().Property(diario => diario.Entrada).HasMaxLength(5000).IsRequired();
        builder.Entity<Metas>().Property(meta => meta.Descricao).HasMaxLength(160).IsRequired();
        builder.Entity<Metas>().Property(meta => meta.Status).HasMaxLength(30).IsRequired();
        }
    }
}
