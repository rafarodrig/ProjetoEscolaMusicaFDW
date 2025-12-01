using EscolaMusica.Models;
using System.ComponentModel.DataAnnotations;
using static EscolaMusica.Models.Professor; // Para acessar o enum StatusProfessor

namespace EscolaMusica.ViewModels
{
    public class ProfessorCadastroViewModel
    {
        // =========================================================
        // A. CAMPOS DE AUTENTICAÇÃO (Identity)
        // =========================================================

        [Required(ErrorMessage = "O Email é obrigatório.")]
        [EmailAddress(ErrorMessage = "Formato de email inválido.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "A Senha é obrigatória.")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "A senha deve ter pelo menos 6 caracteres.")]
        public string Senha { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirme a Senha")]
        [Compare("Senha", ErrorMessage = "A senha e a confirmação de senha não coincidem.")]
        public string ConfirmaSenha { get; set; }


        // =========================================================
        // B. CAMPOS PESSOAIS (Do seu Model Usuario)
        // =========================================================

        // Mapeia para NomeCompleto no Usuario
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [Display(Name = "Nome completo")]
        [MinLength(3, ErrorMessage = "O nome deve ter pelo menos 3 caracteres.")]
        [MaxLength(80, ErrorMessage = "O nome pode ter no máximo 80 caracteres.")]
        public string NomeCompleto { get; set; } = string.Empty;

        // Mapeia para CPF no Usuario
        [Required(ErrorMessage = "O CPF é obrigatório.")]
        [Display(Name = "CPF")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "O CPF deve conter 11 dígitos.")]
        public string CPF { get; set; } = string.Empty;

        // Mapeia para Telefone no Usuario (Note que IdentityUser já tem uma propriedade PhoneNumber)
        [Required(ErrorMessage = "O telefone é obrigatório.")]
        [Phone(ErrorMessage = "Telefone inválido.")]
        [Display(Name = "Telefone para contato")]
        public string Telefone { get; set; } = string.Empty; // Mapeado para a propriedade Telefone ou PhoneNumber, dependendo de como você mapeou seu Usuario

        // Mapeia para DataNascimento no Usuario
        [Required(ErrorMessage = "A data de nascimento é obrigatória.")]
        [Display(Name = "Data de nascimento")]
        [DataType(DataType.Date)]
        public DateTime DataNascimento { get; set; } = DateTime.Now;


        // =========================================================
        // C. CAMPOS ESPECÍFICOS DO PROFESSOR (Do seu Model Professor)
        // =========================================================

        // Mapeia para Especialidade no Professor
        [Required(ErrorMessage = "A especialidade é obrigatória.")]
        [Display(Name = "Instrumento principal / especialidade")]
        [MaxLength(60, ErrorMessage = "A especialidade pode ter no máximo 60 caracteres.")]
        public string Especialidade { get; set; } = string.Empty;

        // Mapeia para DataContratacao no Professor
        [Display(Name = "Data de contratação")]
        [DataType(DataType.Date)]
        // Não usamos [Required] aqui se você preencher com DateTime.Now no Controller caso o campo esteja vazio.
        public DateTime DataContratacao { get; set; } = DateTime.Now;

        // Mapeia para Status no Professor
        [Display(Name = "Status Inicial")]
        public StatusProfessor StatusInicial { get; set; } = StatusProfessor.Ativo; // Renomeado para evitar conflito/confusão
    }
}
