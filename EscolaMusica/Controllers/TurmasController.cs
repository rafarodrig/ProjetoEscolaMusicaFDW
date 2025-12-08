using EscolaMusica.Data;
using EscolaMusica.Models;
using EscolaMusica.Utils;
using EscolaMusica.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol.Plugins;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EscolaMusica.Controllers
{
    public class TurmasController : Controller
    {
        private readonly EscolaMusicaContext _context;
        private readonly UserManager<Usuario> _userManager;

        public TurmasController(EscolaMusicaContext context, UserManager<Usuario> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Turmas
        [Authorize(Roles = "Admin,Aluno")]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var turmasInscritasIds = new List<int>();

            // Carrega as IDs das turmas em que o usuario (aluno) estiver logado.
            if (!string.IsNullOrEmpty(userId))
            {

                var alunoId = await _context.Aluno
                    .Where(a => a.UsuarioId == userId)
                    .Select(a => a.Id)
                    .FirstOrDefaultAsync();

                if (alunoId != 0)
                {
                    // Busca as IDs das Turmas onde o Aluno está Ativo
                    turmasInscritasIds = await _context.Matricula
                    .Where(m => m.AlunoId == alunoId && m.Status != StatusMatricula.Ativa)
                        .Select(m => m.TurmaId.Value)
                        .ToListAsync();

                    ViewData["TurmasInscritas"] = turmasInscritasIds;
                    ViewData["UserId"] = turmasInscritasIds;
                }
            }
            // Passar a lista para a View
            ViewData["TurmasInscritas"] = turmasInscritasIds;


            // 1. Inicia a consulta (IQueryable)
            IQueryable<Turma> turmasQuery = _context.Turma;

            // 2. Aplica o filtro se o usuário for um Aluno
            if (User.IsInRole("Aluno"))
            {
                turmasQuery = turmasQuery.Where(t => t.StatusTurma == StatusTurma.Ativa);
            }

            // 3. Executa a consulta com os Includes e filtros aplicados
            var turmasListagem = await _context.Turma
                    .Include(t => t.Curso)
                    .Select(t => new TurmaListagemViewModel
                    {
                        Id = t.Id,
                        Nome = t.Nome,
                        Valor = t.Curso.Valor,
                        DataInicio = t.DataInicio,
                        DataFim = t.DataFim,
                        StatusTurma = t.StatusTurma,
                        DiaSemana = t.DiaSemana,
                        Turno = t.Turno,
                        ProfessorNome = t.Professor!.Usuario!.NomeCompleto,
                        SalaNome = t.Sala!.Nome,

                        // CÁLCULO DA QUANTIDADE DE ALUNOS QUE NÃO CANCELARAM A MATRÍCULA 
                        AlunosAtivos = t.Matriculas.Count(m => m.Status != StatusMatricula.Cancelada)

                    })
                    .OrderBy(t => t.Nome)
                    .ToListAsync();

            return View(turmasListagem);
        }

        // GET: Turmas/Details/5
        [Authorize(Roles = "Admin,Aluno,Professor")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var turma = await _context.Turma
        .Include(t => t.Curso)
        .Include(t => t.Sala)
        .Include(t => t.Professor)
            .ThenInclude(p => p.Usuario)
        .FirstOrDefaultAsync(m => m.Id == id);

            if (turma == null)
            {
                return NotFound();
            }

            int alunosAtivos = await ContarMatriculasAtivasPorTurma(turma.Id);
            ViewData["AlunosAtivos"] = alunosAtivos;

            return View(turma);
        }

        // GET: Turmas/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            var professores = _context.Professor
                .Include(t => t.Usuario) // Incluir o curso para mostrar detalhes
                .Where(p => p.Status == StatusProfessor.Ativo)
                .Select(t => new
                {
                    t.Id,
                    Nome = $"{t.Usuario.NomeCompleto} - {t.Usuario.CPF}"
                })
                .ToList();

            ViewData["CursoId"] = new SelectList(_context.Curso, "Id", "Nome");
            ViewData["ProfessorId"] = new SelectList(professores, "Id", "Nome");
            ViewData["SalaId"] = new SelectList(_context.Sala, "Id", "Nome");
            return View();
        }

        // POST: Turmas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Id,DataInicio,Nome,DataFim,Turno,DiaSemana,StatusTurma,CursoId,SalaId,ProfessorId")] Turma turma)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    turma.Nome = turma.Nome.Trim().CapitalizarPrimeiraLetra();

                    _context.Add(turma);
                    await _context.SaveChangesAsync();

                    TempData["Sucesso"] = "Turma criada com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    TempData["Erro"] = "Não foi possível salvar a turma. Tente novamente.";
                    ModelState.AddModelError("", $"Erro: {ex.Message}");
                }
            }


            var professores = _context.Professor
                .Include(t => t.Usuario)
                .Select(t => new
                {
                    t.Id,
                    Nome = $"{t.Usuario.NomeCompleto} - {t.Usuario.CPF}"
                })
                .ToList();

            ViewData["CursoId"] = new SelectList(_context.Curso, "Id", "Nome", turma.CursoId);
            ViewData["ProfessorId"] = new SelectList(professores, "Id", "Nome", turma.ProfessorId);
            ViewData["SalaId"] = new SelectList(_context.Sala, "Id", "Nome", turma.SalaId);

            return View(turma);
        }

        // GET: Turmas/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var turma = await _context.Turma.FindAsync(id);
            if (turma == null)
            {
                return NotFound();
            }

            var professores = _context.Professor
            .Include(t => t.Usuario)
            .Where(p => p.Status == StatusProfessor.Ativo)
            .Select(t => new
            {
                t.Id,
                Nome = $"{t.Usuario.NomeCompleto} - {t.Usuario.CPF}"
            })
            .ToList();


            ViewData["CursoId"] = new SelectList(_context.Curso, "Id", "Nome", turma.CursoId);
            ViewData["ProfessorId"] = new SelectList(professores, "Id", "Nome", turma.ProfessorId);
            ViewData["SalaId"] = new SelectList(_context.Sala, "Id", "Nome", turma.SalaId);
            return View(turma);
        }

        // POST: Turmas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,DataInicio,Nome,DataFim,Turno,StatusTurma,DiaSemana,CursoId,SalaId,ProfessorId")] Turma turma)
        {

            if (id != turma.Id)
            {
                TempData["Erro"] = "Turma não encontrada.";
                return RedirectToAction(nameof(Index));
            }

            if (ModelState.IsValid)
            {
                // 1. Buscar a Turma original no banco
                var turmaOriginal = await _context.Turma.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);
                if (turmaOriginal == null) return NotFound();

                // 🚨 2. VERIFICAÇÃO CHAVE: MUDANÇA PARA CONCLUÍDA 🚨
                if (turmaOriginal.StatusTurma != StatusTurma.Concluida && turma.StatusTurma == StatusTurma.Concluida)
                {
                    await ProcessarConclusaoTurma(turma.Id);
                    //TempData["Info"] = "Status da turma alterado para Concluída. As matrículas foram avaliadas e atualizadas.";
                }

                try
                {
                    turma.Nome = turma.Nome.Trim().CapitalizarPrimeiraLetra();
                    _context.Update(turma);
                    await _context.SaveChangesAsync();

                    TempData["Sucesso"] = "Turma atualizada com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TurmaExists(turma.Id))
                    {
                        TempData["Erro"] = "Erro: A turma não existe mais no banco de dados.";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        TempData["Erro"] = "Erro inesperado ao atualizar a turma.";
                        throw;
                    }
                }
                catch (Exception ex)
                {
                    TempData["Erro"] = $"Erro ao atualizar a turma: {ex.Message}";
                    return RedirectToAction(nameof(Index));
                }
            }

            // Caso o ModelState seja inválido → Preencher selects novamente
            var professores = _context.Professor
                .Include(t => t.Usuario)
                .Select(t => new
                {
                    t.Id,
                    Nome = $"{t.Usuario.NomeCompleto} - {t.Usuario.CPF}"
                })
                .ToList();

            ViewData["CursoId"] = new SelectList(_context.Curso, "Id", "Nome", turma.CursoId);
            ViewData["ProfessorId"] = new SelectList(professores, "Id", "Nome", turma.ProfessorId);
            ViewData["SalaId"] = new SelectList(_context.Sala, "Id", "Nome", turma.SalaId);

            TempData["Erro"] = "Existem erros no formulário. Verifique os campos destacados.";
            return View(turma);
        }


        // GET: Turmas/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var turma = await _context.Turma
                .Include(t => t.Curso)
                .Include(t => t.Sala)
                .Include(t => t.Professor)
                .ThenInclude(p => p.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (turma == null)
            {
                return NotFound();
            }

            return View(turma);
        }

        // POST: Turmas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var turma = await _context.Turma.FindAsync(id);
            if (turma != null)
            {
                _context.Turma.Remove(turma);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TurmaExists(int id)
        {
            return _context.Turma.Any(e => e.Id == id);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Professor")]
        public async Task<IActionResult> AlunosMatriculados(int id)
        {
            // Busca a turma com todas as relações necessárias
            var turma = await _context.Turma

                // Matrículas da turma
                .Include(t => t.Matriculas)

                    // Aluno dentro da matrícula
                    .ThenInclude(m => m.Aluno)

                        // Usuário dentro do aluno
                        .ThenInclude(a => a.Usuario)

                // Outras informações da Turma
                .Include(t => t.Curso)
                .Include(t => t.Sala)
                .Include(t => t.Professor)
                    .ThenInclude(p => p.Usuario)

                .FirstOrDefaultAsync(t => t.Id == id);

            if (turma == null)
            {
                return NotFound();
            }

            // Garante que exista a lista de matrículas (evita null em views)
            turma.Matriculas = turma.Matriculas ?? new List<Matricula>();

            return View(turma);
        }
        private async Task<int> ContarMatriculasAtivasPorTurma(int turmaId)
        {
            // O CountAsync aplica o filtro antes de contar, otimizando a consulta no banco.
            return await _context.Matricula
                                 .CountAsync(m => m.TurmaId == turmaId &&
                                                  m.Status != StatusMatricula.Cancelada );
        }
    

        private async Task ProcessarConclusaoTurma(int turmaId)
                {
                    // A. Buscar todas as matrículas ativas da turma, incluindo o conceito.
                    var matriculasAtivas = await _context.Matricula
                        .Where(m => m.TurmaId == turmaId && m.Status == StatusMatricula.Ativa)
                        .ToListAsync();

                    foreach (var matricula in matriculasAtivas)
                    {

                        // Se a matrícula não tiver conceito (o que não deveria ocorrer, mas é bom verificar)
                        if (matricula.Conceito == Conceito.NaoAvaliado)
                        {
                            matricula.Status = StatusMatricula.Reprovado;
                        }
                        else if (matricula.Conceito == Conceito.A ||
                                 matricula.Conceito == Conceito.B ||
                                 matricula.Conceito == Conceito.C)
                        {
                            // APROVADO
                            matricula.Status = StatusMatricula.Aprovado;
                        }
                        else
                        {
                            matricula.Status = StatusMatricula.Reprovado;
                        }

                        _context.Update(matricula);
                    }

       
                    await _context.SaveChangesAsync();
                }
            }
}
