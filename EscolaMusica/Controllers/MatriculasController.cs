using EscolaMusica.Data;
using EscolaMusica.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EscolaMusica.Controllers
{
    public class MatriculasController : Controller
    {
        private readonly EscolaMusicaContext _context;

        public MatriculasController(EscolaMusicaContext context)
        {
            _context = context;
        }

        // GET: Matriculas
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            //if(User.)
            var matriculas = _context.Matricula
                    // 1. Incluir a Turma
                    .Include(m => m.Turma)

                    // 2. Incluir o Aluno
                    .Include(m => m.Aluno)
                        // 3. Incluir o Usuario do Aluno (para obter o nome)
                        .ThenInclude(a => a.Usuario)
                    .OrderByDescending(m => m.DataMatricula); // Ordena pela mais recente

            return View(await matriculas.ToListAsync());
        }

        // GET: Matriculas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var matricula = await _context.Matricula
                .Include(m => m.Aluno)
                .ThenInclude(m => m.Usuario)
                .Include(m => m.Turma)
                .ThenInclude(m => m.Curso)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (matricula == null)
            {
                return NotFound();
            }

            return View(matricula);
        }

        // GET: Matriculas/Create
        public IActionResult Create()
        {
            var turmasDisponiveis = _context.Turma
                .Include(t => t.Curso) // Incluir o curso para mostrar detalhes
                .Select(t => new
                {
                    t.Id,
                    NomeCompleto = $"({t.Nome}) {t.DiaSemana} - {t.Turno}"
                })
                .ToList();

            var alunos = _context.Aluno
                .Include(a => a.Usuario)
                .Select(a => new
                {
                    a.Id,
                    NomeCompleto = $"{a.Usuario.NomeCompleto} - CPF: {a.Usuario.CPF}"
                })
                .ToList();


            ViewData["AlunoId"] = new SelectList(alunos, "Id", "NomeCompleto");
            ViewData["TurmaId"] = new SelectList(turmasDisponiveis, "Id", "NomeCompleto");

            return View();
        }

        // POST: Matriculas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,AlunoId,TurmaId,DataMatricula,Conceito,Status")] Matricula matricula)
        {
            
            if (ModelState.IsValid)
            {

                bool jaExiste = await _context.Matricula
                    .AnyAsync(m => m.AlunoId == matricula.AlunoId &&
                                   m.TurmaId == matricula.TurmaId);

                if (jaExiste)
                {
                    TempData["Erro"] = $"Este aluno já está matriculado nesta turma.";
                    //ModelState.AddModelError(string.Empty, "Este aluno já está matriculado nesta turma.");
                }
                else
                {
                    try
                    {
                        _context.Add(matricula);
                        await _context.SaveChangesAsync();
                        TempData["Sucesso"] = $"Matricula criada com sucesso";
                        return RedirectToAction(nameof(Index));
                    }
                    catch (DbUpdateException)
                    {
                        TempData["Erro"] = "Erro ao salvar. Verifique se o aluno já possui uma matrícula ativa para esta turma.";
                        //ModelState.AddModelError(string.Empty, "Erro ao salvar. Verifique se o aluno já possui uma matrícula ativa para esta turma.");
                    }
                }
            }

            var turmasDisponiveis = _context.Turma
            .Include(t => t.Curso) 
            .Select(t => new
            {
                t.Id,
                NomeCompleto = $"({t.Nome}) {t.DiaSemana} - {t.Turno}"
            })
            .ToList();

            var alunos = _context.Aluno
                .Include(a => a.Usuario)
                .Select(a => new
                {
                    a.Id,
                    NomeCompleto = $"{a.Usuario.NomeCompleto} - CPF: {a.Usuario.CPF}"
                })
                .ToList();


            ViewData["AlunoId"] = new SelectList(alunos, "Id", "NomeCompleto", matricula.AlunoId);
            ViewData["TurmaId"] = new SelectList(turmasDisponiveis, "Id", "NomeCompleto", matricula.TurmaId);
            return View(matricula);
        }

        // GET: Matriculas/Edit/5
        [Authorize(Roles = "Aluno,Admin,Professor")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var matricula = await _context.Matricula
                  .Include(m => m.Aluno)
                      .ThenInclude(a => a.Usuario) 
                  .Include(m => m.Turma)
                      .ThenInclude(t => t.Curso) 
                  .FirstOrDefaultAsync(m => m.Id == id);

            if (matricula == null)
            {
                return NotFound();
            }


            var turmasDisponiveis = _context.Turma
                .Include(t => t.Curso) 
                .Select(t => new
                {
                    t.Id,
                    NomeCompleto = $"({t.Nome}) {t.DiaSemana} - {t.Turno}"
                })
                .ToList();

            var alunos = _context.Aluno
                .Include(a => a.Usuario)
                .Select(a => new
                {
                    a.Id,
                    NomeCompleto = $"{a.Usuario.NomeCompleto} - CPF: {a.Usuario.CPF}"
                })
                .ToList();


            ViewData["AlunoId"] = new SelectList(alunos, "Id", "NomeCompleto", matricula.AlunoId);
            ViewData["TurmaId"] = new SelectList(turmasDisponiveis, "Id", "NomeCompleto", matricula.TurmaId);
            return View(matricula);
        }

        // POST: Matriculas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,AlunoId,TurmaId,DataMatricula,Conceito,Status")] Matricula matricula)
        {
            if (id != matricula.Id)
            {
                TempData["Erro"] = "A matrícula informada não foi encontrada.";
                return RedirectToAction(nameof(Index));
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(matricula);
                    await _context.SaveChangesAsync();

                    TempData["Sucesso"] = "Dados da matrícula foram atualizados com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MatriculaExists(matricula.Id))
                    {
                        TempData["Erro"] = "A matrícula não existe mais no banco de dados.";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        TempData["Erro"] = "Ocorreu um erro ao atualizar a matrícula. Tente novamente.";
                        return RedirectToAction(nameof(Index));
                    }
                }
            }

            // Se chegou aqui, houve erro de validação — manter mensagem amigável
            TempData["Erro"] = "Não foi possível salvar as alterações. Verifique os dados e tente novamente.";

            var turmasDisponiveis = _context.Turma
                .Include(t => t.Curso)
                .Select(t => new
                {
                    t.Id,
                    NomeCompleto = $"({t.Nome}) {t.DiaSemana} - {t.Turno}"
                })
                .ToList();

            var alunos = _context.Aluno
                .Include(a => a.Usuario)
                .Select(a => new
                {
                    a.Id,
                    NomeCompleto = $"{a.Usuario.NomeCompleto} - CPF: {a.Usuario.CPF}"
                })
                .ToList();

            ViewData["AlunoId"] = new SelectList(alunos, "Id", "NomeCompleto", matricula.AlunoId);
            ViewData["TurmaId"] = new SelectList(turmasDisponiveis, "Id", "NomeCompleto", matricula.TurmaId);

            return View(matricula);
        }

        // GET: Matriculas/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var matricula = await _context.Matricula
                .Include(m => m.Aluno)
                .ThenInclude(m => m.Usuario)
                .Include(m => m.Turma)
                .ThenInclude(m => m.Curso)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (matricula == null)
            {
                return NotFound();
            }

            return View(matricula);
        }

        // POST: Matriculas/Delete/5
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var matricula = await _context.Matricula.FindAsync(id);
            if (matricula != null)
            {
                _context.Matricula.Remove(matricula);
            }

            await _context.SaveChangesAsync();
            TempData["Sucesso"] = $"Matricula excluida com sucesso";
            return RedirectToAction(nameof(Index));
        }

        private bool MatriculaExists(int id)
        {
            return _context.Matricula.Any(e => e.Id == id);
        }
    }
}
