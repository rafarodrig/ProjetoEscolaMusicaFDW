using EscolaMusica.Data;
using EscolaMusica.Models;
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

            // 2. Se o usuário estiver logado (e for um Aluno), carregue as IDs das turmas em que ele está inscrito.
            if (!string.IsNullOrEmpty(userId))
            {
                // Encontrar o AlunoId
                var alunoId = await _context.Aluno
                    .Where(a => a.UsuarioId == userId)
                    .Select(a => a.Id)
                    .FirstOrDefaultAsync();

                if (alunoId != 0)
                {
                    // Busca as IDs das Turmas onde o Aluno está Ativo ou Trancado (ou conforme sua regra)
                    turmasInscritasIds = await _context.Matricula
                    .Where(m => m.AlunoId == alunoId && m.Status == StatusMatricula.Ativa)
                        .Select(m => m.TurmaId.Value)
                        .ToListAsync();

                    // 3. Passar a lista de IDs para a View via ViewData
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
                // SUBSTITUA ESTA CONDIÇÃO PELO SEU CRITÉRIO DE TURMA ATIVA
                // EX: Se Turma tiver uma propriedade booleana 'Ativa'
                // turmasQuery = turmasQuery.Where(t => t.Ativa == true);

                // EX: Se Turma tiver um campo de status 'Status' (Enum)
                turmasQuery = turmasQuery.Where(t => t.StatusTurma == StatusTurma.Ativa);
            }

            // 3. Executa a consulta com os Includes e filtros aplicados
            var turmas = await turmasQuery
                .Include(t => t.Curso)
                .Include(t => t.Sala)
                .Include(t => t.Professor)
                    .ThenInclude(p => p.Usuario)
                .OrderBy(t => t.Nome) // Opcional: ordenar
                .ToListAsync();

            return View(turmas);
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
        // 1. Incluir a coleção de Matrículas
        .Include(t => t.Matriculas)
            // 2. Incluir o Aluno dentro de cada Matrícula
            .ThenInclude(m => m.Aluno)
                // 3. Incluir o Usuário dentro do Aluno (para obter o NomeCompleto)
                .ThenInclude(a => a.Usuario)
        // Incluir outras FKs necessárias para a view (Curso, Sala, Professor)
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

        // GET: Turmas/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["CursoId"] = new SelectList(_context.Curso, "Id", "Nome");
            ViewData["ProfessorId"] = new SelectList(_context.Professor, "Id", "Especialidade");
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
                    // 2. Adiciona o objeto Turma ao DbContext
                    _context.Add(turma);

                    // 3. Salva as mudanças no banco de dados
                    await _context.SaveChangesAsync();

                    // 4. Redireciona para a lista de turmas
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    // Lidar com exceções de banco de dados, se necessário
                    ModelState.AddModelError("", $"Não foi possível salvar a turma. Erro: {ex.Message}");
                }
            }
            ViewData["CursoId"] = new SelectList(_context.Curso, "Id", "Nome", turma.CursoId);
            ViewData["ProfessorId"] = new SelectList(_context.Professor, "Id", "Especialidade", turma.ProfessorId);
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
            ViewData["CursoId"] = new SelectList(_context.Curso, "Id", "Nome", turma.CursoId);
            ViewData["ProfessorId"] = new SelectList(_context.Professor, "Id", "Especialidade", turma.ProfessorId);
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
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(turma);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TurmaExists(turma.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CursoId"] = new SelectList(_context.Curso, "Id", "Nome", turma.CursoId);
            ViewData["ProfessorId"] = new SelectList(_context.Professor, "Id", "Especialidade", turma.ProfessorId);
            ViewData["SalaId"] = new SelectList(_context.Sala, "Id", "Nome", turma.SalaId);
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
    }
}
