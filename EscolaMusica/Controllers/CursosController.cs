using EscolaMusica.Data;
using EscolaMusica.Models;
using EscolaMusica.Utils;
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
    
    public class CursosController : Controller
    {
        private readonly EscolaMusicaContext _context;

        public CursosController(EscolaMusicaContext context)
        {
            _context = context;
        }
        [Authorize(Roles = "Admin")]
        // GET: Cursos
        public async Task<IActionResult> Index()
        {
            return View(await _context.Curso.ToListAsync());
        }

        // GET: Cursos/Details/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var curso = await _context.Curso
                .FirstOrDefaultAsync(m => m.Id == id);
            if (curso == null)
            {
                return NotFound();
            }

            return View(curso);
        }

        // GET: Cursos/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Cursos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nome,Descricao,CargaHoraria,Valor")] Curso curso)
        {
            if (ModelState.IsValid)
            {
                curso.Nome = curso.Nome.Trim().CapitalizarNome();
                curso.Descricao = curso?.Descricao?.CapitalizarPrimeiraLetra();

                if (string.IsNullOrWhiteSpace(curso.Descricao))
                {
                    curso.Descricao = "Nenhuma";
                }

                _context.Add(curso);
                await _context.SaveChangesAsync();

                TempData["Sucesso"] = "Curso criado com sucesso!";
                return RedirectToAction(nameof(Index));
            }

            TempData["Erro"] = "Não foi possível criar o curso. Verifique os dados.";
            return View(curso);
        }


        // GET: Cursos/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var curso = await _context.Curso.FindAsync(id);
            if (curso == null)
            {
                return NotFound();
            }
            return View(curso);
        }

        // POST: Cursos/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nome,Descricao,CargaHoraria,Valor")] Curso curso)
        {
            if (id != curso.Id)
            {
                TempData["Erro"] = "O curso informado não foi encontrado.";
                return RedirectToAction(nameof(Index));
            }

            if (ModelState.IsValid)
            {
                try
                {
                    
                    curso.Nome = curso.Nome.Trim().CapitalizarNome();
                    curso.Descricao = curso.Descricao.CapitalizarPrimeiraLetra();

                    if (string.IsNullOrWhiteSpace(curso.Descricao))
                    {
                        curso.Descricao = "Nenhuma";
                    }

                    _context.Update(curso);
                    await _context.SaveChangesAsync();

                    TempData["Sucesso"] = "Curso atualizado com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CursoExists(curso.Id))
                    {
                        TempData["Erro"] = "O curso não existe mais no sistema.";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        TempData["Erro"] = "Erro de concorrência ao atualizar o curso. Tente novamente.";
                        throw;
                    }
                }
                catch (Exception)
                {
                    TempData["Erro"] = "Ocorreu um erro inesperado ao salvar as alterações.";
                    return RedirectToAction(nameof(Index));
                }
            }

            TempData["Erro"] = "Existem erros no formulário. Verifique os campos e tente novamente.";
            return View(curso);
        }


        // GET: Cursos/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var curso = await _context.Curso
                .FirstOrDefaultAsync(m => m.Id == id);
            if (curso == null)
            {
                return NotFound();
            }

            return View(curso);
        }

        // POST: Cursos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var curso = await _context.Curso.FindAsync(id);
            if (curso != null)
            {
                _context.Curso.Remove(curso);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CursoExists(int id)
        {
            return _context.Curso.Any(e => e.Id == id);
        }
    }
}
