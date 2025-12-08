using System.ComponentModel.DataAnnotations;

namespace EscolaMusica.Models
{
    public class Matricula
    {
        public int Id { get; set; }

        // FK para Aluno (Obrigatória)
        [Required(ErrorMessage = "O aluno é obrigatório.")]
        [Display(Name = "Aluno")]
        public int AlunoId { get; set; }
        public Aluno? Aluno { get; set; }


        // FK para Turma (pode ser opcional — confirme sua regra de negócio)
        [Display(Name = "Turma")]
        public int? TurmaId { get; set; }
        public Turma? Turma { get; set; }


        // Atributos
        [Display(Name = "Data da matrícula")]
        public DateTime DataMatricula { get; set; } = DateTime.Now;


        [Required]
        [Display(Name = "Status da matrícula")]
        public StatusMatricula Status { get; set; } = StatusMatricula.Ativa;

        [Required]
        [Display(Name = "Conceito")]
        public Conceito Conceito { get; set; } = Conceito.NaoAvaliado;
    }


    public enum StatusMatricula
    {
        [Display(Name = "Em Andamento")]
        Ativa = 1,

        Aprovado = 2,
        
        Reprovado = 3,

        Cancelada = 4,
    }
    public enum Conceito
    {
        [Display(Name = "Não avaliado")]
        NaoAvaliado = 0,

        A = 1,

        B = 2,

        C = 3,

        D = 4
    }
}
