using EscolaMusica.Models;
using System.ComponentModel.DataAnnotations;

namespace EscolaMusica.ViewModels
{
    public class ProfessorEdicaoViewModel
    {
        // IDs Chave
        public int ProfessorId { get; set; }
        public string UsuarioId { get; set; } = string.Empty;

        // ==============================================
        // B. CAMPOS PESSOAIS (Editáveis do seu Model Usuario)
        // ==============================================

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [Display(Name = "Nome completo")]
        [MaxLength(80)]
        public string NomeCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "O Email é obrigatório.")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "O CPF é obrigatório.")]
        [StringLength(11, MinimumLength = 11)]
        public string CPF { get; set; } = string.Empty;

        [Required(ErrorMessage = "O telefone é obrigatório.")]
        [Phone]
        [Display(Name = "Telefone")]
        public string Telefone { get; set; } = string.Empty;

        // ==============================================
        // C. CAMPOS ESPECÍFICOS DO PROFESSOR (Seu Model Professor)
        // ==============================================

        [Required(ErrorMessage = "A especialidade é obrigatória.")]
        [Display(Name = "Instrumento / Especialidade")]
        [MaxLength(60)]
        public string Especialidade { get; set; } = string.Empty;

        [Display(Name = "Data de Contratação")]
        [DataType(DataType.Date)]
        public DateTime DataContratacao { get; set; }

        [Display(Name = "Status")]
        public StatusProfessor Status { get; set; }
    }
}