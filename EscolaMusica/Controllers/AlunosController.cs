using EscolaMusica.Data;
using EscolaMusica.Models;
using EscolaMusica.Utils;
using EscolaMusica.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EscolaMusica.Controllers
{

    public class AlunosController : Controller
    {
        private readonly EscolaMusicaContext _context;
        private readonly UserManager<Usuario> _userManager;

        public AlunosController(EscolaMusicaContext context, UserManager<Usuario> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        // GET: Alunos
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var escolaMusicaContext = _context.Aluno.Include(a => a.Usuario);
            return View(await escolaMusicaContext.ToListAsync());
        }
        [HttpGet]
        [Authorize(Roles = "Aluno")]
        public async Task<IActionResult> MinhasMatriculas()
        {
            // 1. Obter o ID do usuário logado (UsuarioId)
            var userId = _userManager.GetUserId(User);

            if (userId == null)
            {
                return Unauthorized(); // O usuário deveria estar logado, mas não está
            }

            // 2. Encontrar o AlunoId correspondente ao UsuarioId

            var aluno = await _context.Aluno
                .FirstOrDefaultAsync(a => a.UsuarioId == userId);

            if (aluno == null)
            {
                // O usuário está logado, mas não tem um registro de Aluno associado
                return View("Erro", "Seu perfil de aluno não foi encontrado. Contate a administração.");
            }

            // 3. Consultar as Matrículas, incluindo Turma e Professor
            var matriculas = await _context.Matricula
                .Where(m => m.AlunoId == aluno.Id)
                // Incluir Turma (e seu Professor e o Usuario do Professor) para buscar detalhes
                .Include(m => m.Turma)
                    .ThenInclude(t => t.Professor)
                        .ThenInclude(p => p.Usuario)
                .ToListAsync();

            // 4. Mapear para o ViewModel
            var listagemViewModel = matriculas
                .Select(m => new MatriculaAlunoViewModel
                {
                    MatriculaId = m.Id,
                    DataMatricula = m.DataMatricula,
                    Status = m.Status,

                    // Dados da Turma (se TurmaId não for nulo)
                    NomeTurma = m.Turma?.Nome ?? "Turma Pendente",

                    NomeProfessor = m.Turma?.Professor?.Usuario?.NomeCompleto ?? "Professor não atribuído",
                    DiaHoraAula = m.Turma != null ? $"{m.Turma.DiaSemana} - {m.Turma.Turno}" : "A definir"

                }).OrderByDescending(m => m.DataMatricula)
                  .ToList();

            return View(listagemViewModel);
        }

        // GET: Alunos/Details/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var aluno = await _context.Aluno
                .Include(a => a.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (aluno == null)
            {
                return NotFound();
            }

            return View(aluno);
        }

        // GET: Alunos/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View(new AlunoCadastroViewModel());
        }

        [Authorize(Roles = "Admin")]
        // POST: Alunos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AlunoCadastroViewModel model)
        {
            // 1. Validação do ViewModel (Client-Side e Server-Side)
            if (ModelState.IsValid)
            {
                // 2. Mapear e Criar o Usuário IDENTITY (Usuario)

                model.NomeCompleto = model.NomeCompleto.Trim().CapitalizarNome();
                model.Email = model.Email.Trim();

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
                    // 3. ATRIBUIR A ROLE 'Aluno'
                    // É fundamental para a autorização no sistema
                    await _userManager.AddToRoleAsync(identityUser, "Aluno");

                    // 4. CRIAR E SALVAR A ENTIDADE ALUNO (Dados Específicos)
                    var aluno = new Aluno
                    {
                        UsuarioId = identityUser.Id, // Chave Estrangeira: vincula o aluno ao usuário Identity
                    };

                    _context.Add(aluno);
                    await _context.SaveChangesAsync(); // Salva a entidade aluno no DB

                    // 5. Sucesso: Redirecionar
                    return RedirectToAction(nameof(Index)); // Redireciona para a lista de alunos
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

        // GET: Alunos/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // 1. Buscar a entidade Professor, incluindo o Usuario relacionado.
            var aluno = await _context.Aluno
                .Include(p => p.Usuario)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (aluno == null || aluno.Usuario == null)
            {
                return NotFound();
            }

            // 2. Mapear as entidades para o ViewModel
            var viewModel = new AlunoEdicaoViewModel
            {
                AlunoId = aluno.Id,
                UsuarioId = aluno.UsuarioId,

                // Dados do Usuario
                NomeCompleto = aluno.Usuario.NomeCompleto.CapitalizarNome(),
                Email = aluno.Usuario.Email!,
                CPF = aluno.Usuario.CPF,
                Telefone = aluno.Usuario.Telefone,
                DataNascimento = aluno.Usuario.DataNascimento

            };

            return View(viewModel);
        }

        // POST: Alunos/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AlunoEdicaoViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // 1. Buscar as entidades existentes
                    var aluno = await _context.Aluno.FindAsync(model.AlunoId);
                    var usuario = await _userManager.FindByIdAsync(model.UsuarioId);

                    if (aluno == null || usuario == null)
                    {
                        return NotFound();
                    }

                    // Verifica se o CPF foi alterado
                    if (usuario.CPF != model.CPF)
                    {
                        // Se foi alterado, verifica se o novo CPF já pertence a OUTRO usuário.
                        var userWithSameCpf = await _userManager.Users
                            .FirstOrDefaultAsync(u => u.CPF == model.CPF && u.Id != usuario.Id);

                        if (userWithSameCpf != null)
                        {
                            // CPF já está em uso por outro usuário.
                            ModelState.AddModelError("CPF", "Já existe um usuário cadastrado com este CPF.");
                            TempData["Erro"] = "O CPF inserido já está em uso por outro usuário";

                            return View(model);
                        }
                    }

                    model.NomeCompleto = model.NomeCompleto.Trim().CapitalizarNome();
                    model.Email = model.Email.Trim();

                    // 3. Mapear e Atualizar dados do USUARIO (Identity)
                    usuario.NomeCompleto = model.NomeCompleto;
                    usuario.Email = model.Email;
                    usuario.UserName = model.Email; 
                    usuario.CPF = model.CPF; 
                    usuario.Telefone = model.Telefone;

                    var userResult = await _userManager.UpdateAsync(usuario);

                    if (!userResult.Succeeded)
                    {
                        // Lidar com erros do Identity (ex: email duplicado, formato inválido)
                        foreach (var error in userResult.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }
                        TempData["Erro"] = $"Erro ao salvar dados do aluno";
                        return View(model);
                    }

                    // 4. Atualizar dados da entidade Aluno (se houver campos específicos aqui)
                    _context.Update(aluno);
                    await _context.SaveChangesAsync();
                    TempData["Sucesso"] = $"Dados do aluno editados com sucesso";
                }
                catch (DbUpdateConcurrencyException)
                {
                    // Lógica de tratamento de concorrência
                    if (!_context.Aluno.Any(e => e.Id == model.AlunoId))
                    {
                        return NotFound();
                    }
                    throw;
                }

                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: Alunos/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var aluno = await _context.Aluno
                .Include(a => a.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (aluno == null)
            {
                return NotFound();
            }

            return View(aluno);
        }

        // POST: Alunos/Delete/5
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var aluno = await _context.Aluno.FindAsync(id);
            if (aluno != null)
            {
                _context.Aluno.Remove(aluno);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AlunoExists(int id)
        {
            return _context.Aluno.Any(e => e.Id == id);
        }


        //AlunoController.cs(Adicione os usings necessários: UserManager, PerfilViewModel, etc.)

        [HttpGet]
        [Authorize(Roles = "Aluno")]
        public async Task<IActionResult> MeuPerfil()
        {
            // 1. Obter o ID do usuário logado
            var usuarioId = _userManager.GetUserId(User);

            // 2. Buscar o ApplicationUser e o modelo de extensão (Aluno)
            var usuario = await _userManager.FindByIdAsync(usuarioId);
            var aluno = await _context.Aluno.FirstOrDefaultAsync(a => a.UsuarioId == usuarioId);

            if (usuario == null)
            {
                return NotFound($"Não foi possível carregar o usuário com ID '{usuarioId}'.");
            }

            // 3. Mapear dados para o ViewModel
            var model = new AlunoPerfilViewModel
            {
                AlunoId = aluno.Id,
                UsuarioId = aluno.UsuarioId,

                // Dados do Usuario
                NomeCompleto = aluno.Usuario.NomeCompleto,
                Email = aluno.Usuario.Email!,
                CPF = aluno.Usuario.CPF,
                Telefone = aluno.Usuario.Telefone,
            };

            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Aluno")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MeuPerfil(AlunoPerfilViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // 1. Buscar o ApplicationUser e o modelo de extensão
            var usuario = await _userManager.FindByIdAsync(model.UsuarioId);
            var aluno = await _context.Aluno.FirstOrDefaultAsync(a => a.UsuarioId == model.UsuarioId);

            if (usuario == null)
            {
                return NotFound();
            }

            // Verifica se o CPF foi alterado
            if (usuario.CPF != model.CPF)
            {
                // Se foi alterado, verifica se o novo CPF já pertence a OUTRO usuário.
                var userWithSameCpf = await _userManager.Users
                    .FirstOrDefaultAsync(u => u.CPF == model.CPF && u.Id != usuario.Id);

                if (userWithSameCpf != null)
                {
                    // CPF já está em uso por outro usuário.
                    ModelState.AddModelError("CPF", "Já existe um usuário cadastrado com este CPF.");
                    TempData["Erro"] = "O CPF inserido já está em uso por outro usuário";

                    return View(model);
                }
            }
            model.NomeCompleto = model.NomeCompleto.Trim().CapitalizarNome();
            model.Email = model.Email.Trim();
            // 2. Atualizar dados do ApplicationUser
            usuario.NomeCompleto = model.NomeCompleto;
            usuario.CPF = model.CPF;
            usuario.Email = model.Email;
            usuario.Telefone = model.Telefone;
            usuario.UserName = model.Email; // Geralmente, o UserName é o Email

            // 3. Atualizar dados da extensão Aluno (se aplicável)
            if (aluno != null)
            {
                // aluno.InstrumentoPrincipal = model.InstrumentoPrincipal; // Exemplo de atualização
                _context.Update(aluno);
            }

            // 4. Salvar mudanças no Identity e no DbContext
            var result = await _userManager.UpdateAsync(usuario);
            await _context.SaveChangesAsync();

            if (result.Succeeded)
            {
                TempData["Sucesso"] = "Seu perfil foi atualizado com sucesso!";
                // Atualizar o nome na sessão para refletir o novo nome imediatamente
                await _userManager.UpdateNormalizedUserNameAsync(usuario);

                return RedirectToAction(nameof(MeuPerfil));
            } else
            {

                TempData["Erro"] = "Erro ao atualizar seus dados";
            }

            // Se falhar (ex: email já em uso), adicione erros e retorne a View
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }


        [HttpGet]
        [Authorize(Roles = "Aluno")]
        public async Task<IActionResult> ConfirmarMatricula(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Busque os detalhes da Turma, incluindo dados relacionados (Curso, Professor, etc.)
            var turma = await _context.Turma
                .Include(t => t.Curso)
                .Include(t => t.Professor).ThenInclude(p => p.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (turma == null)
            {
                return NotFound();
            }

            // Verificação de Segurança/Regra de Negócio:
            // Evitar que o aluno tente confirmar matrícula em uma turma que já está matriculado.
            var userId = _userManager.GetUserId(User);
            var alunoId = await _context.Aluno
                .Where(a => a.UsuarioId == userId)
                .Select(a => a.Id)
                .FirstOrDefaultAsync();

            if (alunoId != 0)
            {
                bool jaExiste = await _context.Matricula
                    .AnyAsync(m => m.AlunoId == alunoId && m.TurmaId == id && m.Status == StatusMatricula.Ativa);

                if (jaExiste)
                {
                    TempData["Erro"] = "Você já está matriculado nesta turma.";
                    return RedirectToAction("Index", "Turma"); // Redireciona para evitar a tela de confirmação
                }
            }


            return View(turma); // Passa o objeto Turma para a View
        }

        [HttpPost]
        [Authorize(Roles = "Aluno")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarMatricula(int TurmaId) // Recebe apenas o ID da Turma
        {
            // Obter o ID do aluno logado
            var userId = _userManager.GetUserId(User);
            var aluno = await _context.Aluno.FirstOrDefaultAsync(a => a.UsuarioId == userId);

            var curso = await _context.Turma
                .Include(t => t.Curso)
                .FirstOrDefaultAsync(t => t.Id == TurmaId);

            // Verificação de nulidade (segurança)
            if (aluno == null || TurmaId == 0)
            {
                TempData["Erro"] = "Erro ao identificar aluno ou turma.";
                return RedirectToAction("Index", "Turma");
            }

            // 1. Verificação de Duplicidade (Segurança crítica)
            bool jaMatriculado = await _context.Matricula
                .AnyAsync(m => m.AlunoId == aluno.Id && m.TurmaId == TurmaId && m.Status == StatusMatricula.Ativa);

            bool jaMatriculadoCurso = await _context.Matricula
                .Include(m => m.Turma)
                .ThenInclude(t => t.Curso)
                .AnyAsync(m => m.AlunoId == aluno.Id &&
                               m.Turma.CursoId == curso.CursoId &&
                               m.Status == StatusMatricula.Ativa);

            if (jaMatriculado || jaMatriculadoCurso)
            {
                if (jaMatriculado) { 
                
                    TempData["Erro"] = "Sua matrícula nesta turma já foi confirmada anteriormente.";
                
                } else
                {
                    TempData["Erro"] = "Sua matrícula neste curso já foi confirmado anteriormente.";
                }

                return RedirectToAction("Index", "Turmas");
            }

            // 2. Criação da Matrícula
            var novaMatricula = new Matricula
            {
                AlunoId = aluno.Id,
                TurmaId = TurmaId,
                DataMatricula = DateTime.Now,
                Status = StatusMatricula.Ativa
            };

            _context.Matricula.Add(novaMatricula);
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = $"Matrícula na turma '{_context.Turma.Find(TurmaId)?.Nome}' realizada com sucesso!";
            return RedirectToAction(nameof(MinhasMatriculas));
        }

        [HttpGet]
        [Authorize(Roles = "Aluno")]
        public async Task<IActionResult> CancelarMatricula(int? matriculaId)
        {
            if (matriculaId == null)
            {
                return NotFound();

            }

            // 1. Identificar o Aluno logado
            var userId = _userManager.GetUserId(User);
            var aluno = await _context.Aluno.FirstOrDefaultAsync(a => a.UsuarioId == userId);

            if (aluno == null)
            {
                TempData["Erro"] = "Registro de aluno não encontrado.";
                return RedirectToAction("Index", "Turma");
            }

            // 2. Buscar a matrícula ativa para a turma e aluno
            var matricula = await _context.Matricula
                .Include(m => m.Turma)
                .ThenInclude(t => t.Curso) // Para exibir o nome do curso
                .FirstOrDefaultAsync(m => m.AlunoId == aluno.Id &&
                                          m.Id == matriculaId.Value &&
                                          m.Status == StatusMatricula.Ativa);

            if (matricula == null)
            {
                TempData["Erro"] = "Matrícula ativa não encontrada para esta turma.";
                return RedirectToAction("Index", "Turma");
            }

            // Passar a matrícula para a View de confirmação
            return View(matricula);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Aluno")]
        public async Task<IActionResult> ConfirmarCancelamento(int matriculaId) // Recebe o Id da Turma
        {
            // 1. Identificar o Aluno logado
            var userId = _userManager.GetUserId(User);
            var aluno = await _context.Aluno.FirstOrDefaultAsync(a => a.UsuarioId == userId);

            if (aluno == null)
            {
                TempData["Erro"] = "Falha ao identificar o aluno.";
                return RedirectToAction("MinhasMatriculas", "Alunos");
            }

            // 2. Buscar a matrícula ativa para atualização
            var matricula = await _context.Matricula
                .FirstOrDefaultAsync(m => m.Id == matriculaId &&
                                          m.AlunoId == aluno.Id &&
                                          m.Status == StatusMatricula.Ativa);

            if (matricula == null)
            {
                TempData["Erro"] = "Matrícula não encontrada ou já cancelada/inativa.";
                return RedirectToAction("MinhasMatriculas", "Alunos"); // Redireciona para a lista de matrículas do aluno
            }

            // 3. 🚨 Atualizar o status para Cancelada 🚨
            matricula.Status = StatusMatricula.Cancelada;
            //matricula.DataCancelamento = DateTime.Now; // Opcional: registrar data do cancelamento

            try
            {
                _context.Update(matricula);
                await _context.SaveChangesAsync();
                TempData["Sucesso"] = $"Matrícula na turma cancelada com sucesso.";
            }
            catch (Exception ex)
            {
                // Logar o erro (ex)
                TempData["Erro"] = "Ocorreu um erro ao cancelar a matrícula. Tente novamente.";
            }

            // Redireciona para a página de detalhes do perfil ou para a lista de turmas
            return RedirectToAction("MinhasMatriculas", "Alunos");
        }



        [HttpGet]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> AlunoMatriculasRealizadas(int id)
        {
            // 1. Opcional: Verificar se o ID do Aluno existe
            var aluno = await _context.Aluno
                .Include(a => a.Usuario)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (aluno == null)
            {
                return NotFound();
            }

            // 2. Buscar as matrículas do aluno, incluindo os detalhes da Turma e Curso
            var matriculas = await _context.Matricula
                .Include(m => m.Turma)
                    .ThenInclude(t => t.Curso) // Detalhes do Curso
                .Include(m => m.Turma!.Professor)
                    .ThenInclude(p => p.Usuario) // Detalhes do Professor
                .Where(m => m.AlunoId == id)
                .OrderByDescending(m => m.DataMatricula)
                .ToListAsync();

            // Neste exemplo, passaremos a lista de matrículas e usaremos o Aluno via ViewBag/ViewData.
            ViewData["NomeAluno"] = aluno.Usuario!.NomeCompleto;
            ViewData["alunoId"] = aluno.Id;

            return View(matriculas);
        }

    }
}

