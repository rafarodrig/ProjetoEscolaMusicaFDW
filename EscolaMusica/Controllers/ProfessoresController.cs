using EscolaMusica.Data;
using EscolaMusica.Models;
using EscolaMusica.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;

namespace EscolaMusica.Controllers
{
    public class ProfessoresController : Controller
    {
        private readonly EscolaMusicaContext _context;
        private readonly UserManager<Usuario> _userManager;
        public ProfessoresController(EscolaMusicaContext context, UserManager<Usuario> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Professores
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var escolaMusicaContext = _context.Professor.Include(p => p.Usuario);
            return View(await escolaMusicaContext.ToListAsync());
        }

        // GET: Professores/Details/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var professor = await _context.Professor
                .Include(p => p.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (professor == null)
            {
                return NotFound();
            }

            return View(professor);
        }

        // GET: Professores/Create
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            // Opcional: Você pode inicializar aqui listas para DropDowns no ViewModel, se necessário.
            return View(new ProfessorCadastroViewModel());
        }

        // POST: Professores/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(ProfessorCadastroViewModel model)
        {
            // 1. Validação do ViewModel (Client-Side e Server-Side)
            if (ModelState.IsValid)
            {
                // 2. Mapear e Criar o Usuário IDENTITY (Usuario)
                var identityUser = new Usuario
                {
                    UserName = model.Email, // Usando o email como username
                    Email = model.Email,
                    NomeCompleto = model.NomeCompleto,
                    CPF = model.CPF,
                    Telefone = model.Telefone,
                    DataNascimento = model.DataNascimento,
                    EmailConfirmed = true // Opcional: Confirma o email imediatamente para login
                };

                // Tenta criar o usuário e hashear a senha
                var userResult = await _userManager.CreateAsync(identityUser, model.Senha);

                if (userResult.Succeeded)
                {
                    // 3. ATRIBUIR A ROLE 'Teacher' (Professor)
                    // É fundamental para a autorização no sistema
                    await _userManager.AddToRoleAsync(identityUser, "Professor");

                    // 4. CRIAR E SALVAR A ENTIDADE PROFESSOR (Dados Específicos)
                    var professor = new Professor
                    {
                        UsuarioId = identityUser.Id, // Chave Estrangeira: vincula o professor ao usuário Identity
                        Especialidade = model.Especialidade,
                        DataContratacao = model.DataContratacao,
                        Status = model.StatusInicial // Usa o Status inicial do ViewModel
                    };

                    _context.Add(professor);
                    await _context.SaveChangesAsync(); // Salva a entidade Professor no DB

                    // 5. Sucesso: Redirecionar
                    return RedirectToAction(nameof(Index)); // Redireciona para a lista de professores
                }

                // 6. Falha na Criação do Usuário (ex: Email já cadastrado)
                foreach (var error in userResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            // Se houve erros de ModelState ou de Identity, retorna para a View com os dados preenchidos
            return View(model);
        }

        // GET: Professores/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // 1. Buscar a entidade Professor, incluindo o Usuario relacionado.
            var professor = await _context.Professor
                .Include(p => p.Usuario)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (professor == null || professor.Usuario == null)
            {
                return NotFound();
            }

            // 2. Mapear as entidades para o ViewModel
            var viewModel = new ProfessorEdicaoViewModel
            {
                ProfessorId = professor.Id,
                UsuarioId = professor.UsuarioId,

                // Dados do Usuario
                NomeCompleto = professor.Usuario.NomeCompleto,
                Email = professor.Usuario.Email!,
                CPF = professor.Usuario.CPF,
                Telefone = professor.Usuario.Telefone,

                // Dados do Professor
                Especialidade = professor.Especialidade,
                DataContratacao = professor.DataContratacao,
                Status = professor.Status
            };

            return View(viewModel);
        }

        // POST: Professores/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(ProfessorEdicaoViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // 1. Buscar as entidades existentes
                    var professor = await _context.Professor
                        .FindAsync(model.ProfessorId);

                    var usuario = await _userManager.FindByIdAsync(model.UsuarioId);

                    if (professor == null || usuario == null)
                    {
                        return NotFound();
                    }

                    // 2. Mapear e Atualizar dados do USUARIO (Identity)
                    usuario.NomeCompleto = model.NomeCompleto;
                    usuario.Email = model.Email;
                    usuario.UserName = model.Email; // Sempre bom manter o UserName e Email sincronizados
                    usuario.CPF = model.CPF;
                    usuario.Telefone = model.Telefone;

                    var userResult = await _userManager.UpdateAsync(usuario);

                    if (!userResult.Succeeded)
                    {
                        // Lidar com erros do Identity (ex: email duplicado)
                        ModelState.AddModelError("", "Erro ao salvar dados do usuário Identity.");
                        return View(model);
                    }

                    // 3. Mapear e Atualizar dados do PROFESSOR (Entidade)
                    professor.Especialidade = model.Especialidade;
                    professor.DataContratacao = model.DataContratacao;
                    professor.Status = model.Status;

                    _context.Update(professor);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    // Lógica de tratamento de concorrência
                    if (!_context.Professor.Any(e => e.Id == model.ProfessorId))
                    {
                        return NotFound();
                    }
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: Professores/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var professor = await _context.Professor
                .Include(p => p.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (professor == null)
            {
                return NotFound();
            }

            return View(professor);
        }

        // POST: Professores/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var professor = await _context.Professor.FindAsync(id);
            if (professor != null)
            {
                _context.Professor.Remove(professor);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProfessorExists(int id)
        {
            return _context.Professor.Any(e => e.Id == id);
        }

        [HttpGet]
        [Authorize(Roles = "Professor")]
        public async Task<IActionResult> MeuPerfil()
        {
            // 1. Obter o ID do usuário logado
            var userId = _userManager.GetUserId(User);

            // 2. Buscar o ApplicationUser e o modelo de extensão (Aluno)
            var user = await _userManager.FindByIdAsync(userId);
            var professor = await _context.Professor.FirstOrDefaultAsync(a => a.UsuarioId == userId);

            if (user == null)
            {
                return NotFound($"Não foi possível carregar o usuário com ID '{userId}'.");
            }

            // 3. Mapear dados para o ViewModel
            var model = new ProfessorPerfilViewModel
            {
                ProfessorId = professor.Id,
                UsuarioId = professor.UsuarioId,

                // Dados do Usuario
                NomeCompleto = professor.Usuario.NomeCompleto,
                Email = professor.Usuario.Email!,
                CPF = professor.Usuario.CPF,
                Telefone = professor.Usuario.Telefone,

                // Dados do Professor
                Especialidade = professor.Especialidade
            };

            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Professor")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MeuPerfil(ProfessorPerfilViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // 1. Buscar o ApplicationUser e o modelo de extensão
            var user = await _userManager.FindByIdAsync(model.UsuarioId);
            var professor = await _context.Professor.FirstOrDefaultAsync(a => a.UsuarioId == model.UsuarioId);

            if (user == null)
            {
                return NotFound();
            }

            // 2. Atualizar dados do ApplicationUser
            user.NomeCompleto = model.NomeCompleto;
            user.CPF = model.CPF;
            user.Email = model.Email;
            user.Telefone = model.Telefone;
            user.UserName = model.Email;

            // 3. Mapear e Atualizar dados do PROFESSOR (Entidade)
            professor.Especialidade = model.Especialidade;

            _context.Update(professor);
            await _context.SaveChangesAsync();

            // 3. Atualizar dados da extensão Aluno (se aplicável)
            if (professor != null)
            {
                // aluno.InstrumentoPrincipal = model.InstrumentoPrincipal; // Exemplo de atualização
                _context.Update(professor);
            }

            // 4. Salvar mudanças no Identity e no DbContext
            var result = await _userManager.UpdateAsync(user);
            await _context.SaveChangesAsync();

            if (result.Succeeded)
            {
                TempData["Sucesso"] = "Seu perfil foi atualizado com sucesso!";
                // Atualizar o nome na sessão para refletir o novo nome imediatamente
                await _userManager.UpdateNormalizedUserNameAsync(user);

                return RedirectToAction(nameof(MeuPerfil));
            }

            // Se falhar (ex: email já em uso), adicione erros e retorne a View
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        [HttpGet]
        [Authorize(Roles = "Professor")]
        public async Task<IActionResult> MinhasTurmas()
        {
            // 1. Obter o ID do usuário logado (ApplicationUser.Id)
            var userId = _userManager.GetUserId(User);

            // 2. Buscar o ID do Professor (modelo de extensão)
            var professor = await _context.Professor
                .FirstOrDefaultAsync(p => p.UsuarioId == userId);

            if (professor == null)
            {
                TempData["Erro"] = "Registro de professor não encontrado para o usuário logado.";
                return RedirectToAction("Index", "Home");
            }

            // 3. Buscar todas as Turmas associadas a este ProfessorId
            var turmas = await _context.Turma
                .Include(t => t.Curso) // Incluir o curso para exibir o nome
                .Where(t => t.ProfessorId == professor.Id)
                .OrderByDescending(t => t.DataInicio) // Ordenar pela mais recente
                .ToListAsync();

            // 4. Se estiver usando ViewModel, mapeie os dados aqui.
            // Se não, passe a lista de Turmas diretamente:
            return View(turmas);
        }



        [HttpPost]
        [Authorize(Roles = "Professor,Admin")]
        [ValidateAntiForgeryToken] 
        public async Task<IActionResult> AtualizarConceito(int matriculaId, Conceito conceito)
        {

            var userId = _userManager.GetUserId(User);
            var professor = await _context.Professor.FirstOrDefaultAsync(p => p.UsuarioId == userId);

            if (professor == null)
            {
                TempData["Erro"] = "Professor não encontrado.";
                return RedirectToAction(nameof(MinhasTurmas));
            }

            // 2. Buscar e atualizar a Matrícula
            var matricula = await _context.Matricula
                .Include(m => m.Turma)
                .FirstOrDefaultAsync(m => m.Id == matriculaId && m.Turma.ProfessorId == professor.Id);

            if (matricula == null)
            {
                TempData["Erro"] = "Matrícula não encontrada ou você não tem permissão para editá-la.";
                return RedirectToAction(nameof(MinhasTurmas));
            }

            // 3. Aplicar e Salvar o novo Conceito
            matricula.Conceito = conceito; // Supondo que Conceito seja uma string no modelo Matricula
                                           // Se Conceito for uma Enum diretamente, apenas matricula.Conceito = conceito;

            try
            {
                _context.Update(matricula);
                await _context.SaveChangesAsync();
                TempData["Sucesso"] = $"Conceito do aluno atualizado com sucesso na turma '{matricula.Turma.Nome}'.";
            }
            catch (Exception)
            {
                TempData["Erro"] = "Erro ao salvar o conceito.";
            }

            // Redireciona para a mesma página (MinhasTurmas) ou detalhes da turma
            return RedirectToAction("Details", "Turmas", new { id = matricula.TurmaId }); 
        }
    }

    }
