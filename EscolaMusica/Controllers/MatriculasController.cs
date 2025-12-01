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
            ViewData["AlunoId"] = new SelectList(_context.Aluno, "Id", "Id");
            ViewData["TurmaId"] = new SelectList(_context.Turma, "Id", "Id");
            return View();
        }

        // POST: Matriculas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,AlunoId,TurmaId,DataMatricula,Conceito,Status")] Matricula matricula)
        {
            // Verifica primeiro se o modelo está válido com base nas Data Annotations
            if (ModelState.IsValid)
            {

                // 1. Verifica se já existe uma matrícula para este Aluno e Turma.
                bool jaExiste = await _context.Matricula
                    .AnyAsync(m => m.AlunoId == matricula.AlunoId &&
                                   m.TurmaId == matricula.TurmaId);

                if (jaExiste)
                {
                    // 2. Adiciona um erro ao ModelState se for duplicado
                    ModelState.AddModelError(string.Empty, "Este aluno já está matriculado nesta turma.");
                }
                else
                {
                    // 3. Se não for duplicado, prossegue com a criação.
                    try
                    {
                        _context.Add(matricula);
                        await _context.SaveChangesAsync();
                        return RedirectToAction(nameof(Index));
                    }
                    catch (DbUpdateException)
                    {
                        ModelState.AddModelError(string.Empty, "Erro ao salvar. Verifique se o aluno já possui uma matrícula ativa para esta turma.");
                    }
                }
            }
            ViewData["AlunoId"] = new SelectList(_context.Aluno, "Id", "Id", matricula.AlunoId);
            ViewData["TurmaId"] = new SelectList(_context.Turma, "Id", "Id", matricula.TurmaId);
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
                  // 🚨 Adicionar Includes para obter os dados 🚨
                  .Include(m => m.Aluno)
                      .ThenInclude(a => a.Usuario) // Para ter Nome e Email do Aluno
                  .Include(m => m.Turma)
                      .ThenInclude(t => t.Curso) // Para ter Nome do Curso e Turma
                  .FirstOrDefaultAsync(m => m.Id == id);

            if (matricula == null)
            {
                return NotFound();
            }
            ViewData["AlunoId"] = new SelectList(_context.Aluno, "Id", "Id", matricula.AlunoId);
            ViewData["TurmaId"] = new SelectList(_context.Turma, "Id", "Id", matricula.TurmaId);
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
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(matricula);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MatriculaExists(matricula.Id))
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
            ViewData["AlunoId"] = new SelectList(_context.Aluno, "Id", "Id", matricula.AlunoId);
            ViewData["TurmaId"] = new SelectList(_context.Turma, "Id", "Id", matricula.TurmaId);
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
            return RedirectToAction(nameof(Index));
        }

        private bool MatriculaExists(int id)
        {
            return _context.Matricula.Any(e => e.Id == id);
        }
    }
}
