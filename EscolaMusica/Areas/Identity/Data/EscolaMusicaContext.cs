using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using EscolaMusica.Models;

namespace EscolaMusica.Data;

public class EscolaMusicaContext : IdentityDbContext<Usuario, IdentityRole, string>
{
    public EscolaMusicaContext(DbContextOptions<EscolaMusicaContext> options)
        : base(options)
    {
    }

    public DbSet<Aluno>? Aluno { get; set; } = default!;
    public DbSet<Turma>? Turma { get; set; } = default!;
    public DbSet<Matricula>? Matricula { get; set; } = default!;
    public DbSet<Curso>? Curso { get; set; } = default!;
    public DbSet<Professor>? Professor { get; set; } = default!;
    public DbSet<Sala>? Sala { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // MATRICULA → ALUNO (N:1)
        modelBuilder.Entity<Matricula>()
            .HasOne(m => m.Aluno)
            .WithMany(a => a.Matriculas)
            .HasForeignKey(m => m.AlunoId)
            .OnDelete(DeleteBehavior.Restrict);

        // MATRICULA → TURMA (N:1)
        modelBuilder.Entity<Matricula>()
            .HasOne(m => m.Turma)
            .WithMany(t => t.Matriculas)
            .HasForeignKey(m => m.TurmaId)
            .OnDelete(DeleteBehavior.Restrict);

        //modelBuilder.Entity<Matricula>()
        //.HasIndex(m => new { m.AlunoId, m.TurmaId })
        //.IsUnique();

        // Nome da tabela (opcional, mas recomendável)
        modelBuilder.Entity<Matricula>()
            .ToTable("Matriculas");
    }


}