// Data/SeedData.cs

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using EscolaMusica.Data; // Seu DbContext
using EscolaMusica.Models; // Suas Entidades
using System;
using System.Linq;
using System.Threading.Tasks;

namespace EscolaMusica.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<EscolaMusicaContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<Usuario>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // 1. GARANTIR QUE O BANCO ESTÁ CRIADO
            context.Database.EnsureCreated();

            // 2. CRIAR ROLES (ADMIN, PROFESSOR, ALUNO) se não existirem
            await EnsureRolesAsync(roleManager);

            // 3. SEED: PROFESSOR E USUÁRIO PROFESSOR
            var professorUser = await EnsureUserAndProfessorAsync(userManager, context, roleManager, "professor@escola.com", "Professor123!", "Professor Exemplo", "Professor");

            // 4. SEED: ALUNO E USUÁRIO ALUNO
            var alunoUser = await EnsureUserAndAlunoAsync(userManager, context, roleManager, "aluno@escola.com", "Aluno123!", "Aluno Teste", "Aluno");


            // 5. SEED: REGISTROS DE ENTIDADES (Se não houver nenhum curso, por exemplo)
            if (!context.Curso.Any())
            {
                // CRIAR CURSO
                var curso = new Curso
                {
                    Nome = "Violão Clássico",
                    Descricao = "Aulas de violão focadas no repertório clássico.",
                    Valor = 150.00M,
                    CargaHoraria = 60
                };
                context.Curso.Add(curso);

                // CRIAR SALA
                var sala = new Sala { Nome = "Sala 101", Capacidade = 15 };
                context.Sala.Add(sala);

                await context.SaveChangesAsync();

                // CRIAR TURMA (usando o Professor, Curso e Sala criados)
                var turma = new Turma
                {
                    Nome = "VLC-2025-A",
                    DataInicio = DateTime.Now.Date,
                    DataFim = DateTime.Now.Date.AddMonths(6),
                    Turno = Turno.Noite,
                    DiaSemana = DiaSemana.Terca,
                    CursoId = curso.Id,
                    SalaId = sala.Id,
                    ProfessorId = professorUser.Id, // Associa a Turma ao Professor
                    StatusTurma = StatusTurma.Ativa
                };
                context.Turma.Add(turma);
                await context.SaveChangesAsync();

                // CRIAR MATRÍCULA PARA O ALUNO
                var matricula = new Matricula
                {
                    AlunoId = alunoUser.Id, // Associa ao Aluno
                    TurmaId = turma.Id,
                    DataMatricula = DateTime.Now.Date,
                    Status = StatusMatricula.Ativa
                };
                context.Matricula.Add(matricula);

                await context.SaveChangesAsync();
            }
            // OBS: Adicione outras verificações se necessário (ex: if (!context.Turmas.Any()) ...)
        }

        // --- MÉTODOS AUXILIARES ---

        private static async Task EnsureRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            // Substitua os nomes das roles conforme o seu projeto
            string[] roleNames = { "Admin", "Professor", "Aluno" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }
        }

        private static async Task<Professor> EnsureUserAndProfessorAsync(UserManager<Usuario> userManager, EscolaMusicaContext context, RoleManager<IdentityRole> roleManager, string email, string password, string nome, string role)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new Usuario
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    NomeCompleto = nome,
                    CPF = "99999999001",
                    Telefone = "444444444"
                };

                var result = await userManager.CreateAsync(user, password);

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, role);

                    // Cria o registro na tabela de extensão Professor
                    var professor = new Professor { UsuarioId = user.Id };
                    context.Professor.Add(professor);
                    await context.SaveChangesAsync();

                    return professor;
                }
            }

            // Se o usuário já existe, tenta buscar o registro de Professor
            return await context.Professor.FirstOrDefaultAsync(p => p.UsuarioId == user.Id);
        }

        private static async Task<Aluno> EnsureUserAndAlunoAsync(UserManager<Usuario> userManager, EscolaMusicaContext context, RoleManager<IdentityRole> roleManager, string email, string password, string nome, string role)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new Usuario
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    NomeCompleto = nome,
                    CPF = "99999999002",
                    Telefone = "6666666666"
                };

                var result = await userManager.CreateAsync(user, password);

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, role);

                    // Cria o registro na tabela de extensão Aluno
                    var aluno = new Aluno { UsuarioId = user.Id };
                    context.Aluno.Add(aluno);
                    await context.SaveChangesAsync();

                    return aluno;
                }
            }

            // Se o usuário já existe, tenta buscar o registro de Aluno
            return await context.Aluno.FirstOrDefaultAsync(a => a.UsuarioId == user.Id);
        }
    }
}