using EscolaMusica.Models;
using System.ComponentModel.DataAnnotations;
using static EscolaMusica.Models.Aluno;

namespace EscolaMusica.ViewModels
{
    public class AlunoEdicaoViewModel
    {
        // IDs Chave
        public int AlunoId { get; set; }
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


        [Required(ErrorMessage = "A data de nascimento é obrigatória.")]
        [Display(Name = "Data de nascimento")]
        public DateTime DataNascimento { get; set; }




    }
}

