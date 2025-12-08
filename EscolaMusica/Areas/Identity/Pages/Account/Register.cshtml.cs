// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using EscolaMusica.Data;
using EscolaMusica.Models;
using EscolaMusica.Utils;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading;
using System.Threading.Tasks;

namespace EscolaMusica.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly SignInManager<Usuario> _signInManager;
        private readonly UserManager<Usuario> _userManager;
        private readonly IUserStore<Usuario> _userStore;
        private readonly IUserEmailStore<Usuario> _emailStore;
        private readonly ILogger<RegisterModel> _logger;
        private readonly EscolaMusicaContext _context;
        //private readonly IEmailSender _emailSender;

        public RegisterModel(
                // Mudar IdentityUser para Usuario no construtor
                UserManager<Usuario> userManager,
                IUserStore<Usuario> userStore,
                SignInManager<Usuario> signInManager,
                ILogger<RegisterModel> logger,
                EscolaMusicaContext context
                //IEmailSender emailSender
            )
        {
            _userManager = userManager;
            _userStore = userStore;

            _emailStore = GetEmailStore();

            _signInManager = signInManager;
            _logger = logger;
            _context = context;
            //_emailSender = emailSender;
        }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        [BindProperty]
        public InputModel Input { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public string ReturnUrl { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public class InputModel
        {
            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            [Required]
            [EmailAddress]
            [Display(Name = "Email")]
            public string Email { get; set; }

            /// <summary>
            ///     Esta API suporta a infraestrutura da interface de usuário padrão do ASP.NET Core Identity e não deve ser usada
            ///     diretamente no seu código. Esta API pode ser alterada ou removida em futuras versões.
            /// </summary>
            [Required(ErrorMessage = "O campo {0} é obrigatório.")]
            [StringLength(100, ErrorMessage = "A {0} deve ter pelo menos {2} e no máximo {1} caracteres de comprimento.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "Senha")]
            public string Password { get; set; }

            /// <summary>
            ///     Esta API suporta a infraestrutura da interface de usuário padrão do ASP.NET Core Identity e não deve ser usada
            ///     diretamente no seu código. Esta API pode ser alterada ou removida em futuras versões.
            /// </summary>
            [DataType(DataType.Password)]
            [Display(Name = "Confirmar senha")]
            [Compare("Password", ErrorMessage = "A senha e a confirmação de senha não coincidem.")]
            public string ConfirmPassword { get; set; }

            [Required(ErrorMessage = "O nome é obrigatório.")]
            [Display(Name = "Nome completo")]
            [MinLength(3, ErrorMessage = "O nome deve ter pelo menos 3 caracteres.")]
            [MaxLength(80, ErrorMessage = "O nome pode ter no máximo 80 caracteres.")]
            public string NomeCompleto { get; set; } = string.Empty;

            [Required(ErrorMessage = "O CPF é obrigatório.")]
            [Display(Name = "CPF")]
            [StringLength(11, MinimumLength = 11, ErrorMessage = "O CPF deve conter 11 dígitos.")]
            public string CPF { get; set; } = string.Empty;

            [Required(ErrorMessage = "O telefone é obrigatório.")]
            [Phone(ErrorMessage = "Telefone inválido.")]
            [Display(Name = "Telefone para contato")]
            public string Telefone { get; set; } = string.Empty;

            [Required(ErrorMessage = "A data de nascimento é obrigatória.")]
            [Display(Name = "Data de nascimento")]
            public DateTime DataNascimento { get; set; }


        }


        public async Task OnGetAsync(string returnUrl = null)
        {
            ReturnUrl = returnUrl;
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
            if (ModelState.IsValid)
            {

                // 1. Verificar unicidade do CPF
                var userWithSameCpf = await _userManager.Users
                                                        .FirstOrDefaultAsync(u => u.CPF == Input.CPF);

                if (userWithSameCpf != null)
                {
                    // Se encontrar um usuário com o mesmo CPF, adiciona um erro e retorna a página.
                    ModelState.AddModelError("Input.CPF", "Já existe um usuário cadastrado com este CPF.");
                    return Page();
                }

                var user = new Usuario
                {
                    UserName = Input.Email, // Usando o email como username
                    Email = Input.Email,
                    NomeCompleto = Input.NomeCompleto.CapitalizarNome(),
                    CPF = Input.CPF,
                    Telefone = Input.Telefone,
                    DataNascimento = Input.DataNascimento,
                    EmailConfirmed = true // Opcional: Confirma o email imediatamente para login
                };

                await _userStore.SetUserNameAsync(user, Input.Email, CancellationToken.None);
                await _emailStore.SetEmailAsync(user, Input.Email, CancellationToken.None);

                var result = await _userManager.CreateAsync(user, Input.Password);

                var roleResult = await _userManager.AddToRoleAsync(user, "Aluno");
                
                if (result.Succeeded)
                {
                    _logger.LogInformation("User created a new account with password.");

                   
                    var aluno = new Aluno
                    {
                        UsuarioId = user.Id,
                        DataCadastro = DateTime.Now 
                    };

                    _context.Aluno.Add(aluno);
                    await _context.SaveChangesAsync();

                    //var userId = await _userManager.GetUserIdAsync(user);
                    //var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                    //code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                    //var callbackUrl = Url.Page(
                    //    "/Account/ConfirmEmail",
                    //    pageHandler: null,
                    //    values: new { area = "Identity", userId = userId, code = code, returnUrl = returnUrl },
                    //    protocol: Request.Scheme);

                    //await _emailSender.SendEmailAsync(Input.Email, "Confirm your email",
                    //    $"Please confirm your account by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");

                    if (_userManager.Options.SignIn.RequireConfirmedAccount)
                    {
                        return RedirectToPage("RegisterConfirmation", new { email = Input.Email, returnUrl = returnUrl });
                    }
                    else
                    {
                        foreach (var error in roleResult.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }

                        await _signInManager.SignInAsync(user, isPersistent: false);
                        return LocalRedirect(returnUrl);
                    }
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            // If we got this far, something failed, redisplay form
            return Page();
        }

        private IdentityUser CreateUser()
        {
            try
            {
                return Activator.CreateInstance<IdentityUser>();
            }
            catch
            {
                throw new InvalidOperationException($"Can't create an instance of '{nameof(IdentityUser)}'. " +
                    $"Ensure that '{nameof(IdentityUser)}' is not an abstract class and has a parameterless constructor, or alternatively " +
                    $"override the register page in /Areas/Identity/Pages/Account/Register.cshtml");
            }
        }

        private IUserEmailStore<Usuario> GetEmailStore()
        {
            if (!_userManager.SupportsUserEmail)
            {
                throw new NotSupportedException("The default UI requires a user store with email support.");
            }
            return (IUserEmailStore<Usuario>)_userStore;
        }
    }
}
