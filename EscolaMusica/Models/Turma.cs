using System.ComponentModel.DataAnnotations;

namespace EscolaMusica.Models
{
    public class Turma
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome da turma é obrigatório.")]
        [Display(Name = "Nome da turma")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "A data de início é obrigatória.")]
        [Display(Name = "Data de início")]
        public DateTime DataInicio { get; set; }


        [Required(ErrorMessage = "A data de término é obrigatória.")]
        [Display(Name = "Data de término")]
        public DateTime DataFim { get; set; }

        [Required(ErrorMessage = "O turno é obrigatório.")]
        [Display(Name = "Turno")]
        public Turno Turno { get; set; }

        [Required(ErrorMessage = "O dia da semana é obrigatório.")]
        [Display(Name = "Dia da semana")]
        public DiaSemana DiaSemana { get; set; }

        [Required(ErrorMessage = "O status da turma é obrigatório.")]
        [Display(Name = "Status da turma")]
        public StatusTurma StatusTurma { get; set; } = StatusTurma.Ativa;

        // -----------------------------
        // Relacionamento com Curso
        // -----------------------------
        [Required]
        [Display(Name = "Curso")]
        public int CursoId { get; set; }
        public Curso? Curso { get; set; }

        // -----------------------------
        // Relacionamento com Sala
        // -----------------------------
        [Required]
        [Display(Name = "Sala")]
        public int SalaId { get; set; }
        public Sala? Sala { get; set; }

        // -----------------------------
        // Relacionamento com Professor
        // -----------------------------
        [Required]
        [Display(Name = "Professor")]
        public int ProfessorId { get; set; }
        public Professor? Professor { get; set; }

        public ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();
    }

    public enum Turno
    {
        [Display(Name = "Manhã")]
        Manha = 1,

        Tarde = 2,

        Noite = 3
    }

    public enum DiaSemana
    {
        [Display(Name = "Segunda-feira")]
        Segunda = 1,

        [Display(Name = "Terça-feira")]
        Terca = 2,

        [Display(Name = "Quarta-feira")]
        Quarta = 3,

        [Display(Name = "Quinta-feira")]
        Quinta = 4,

        [Display(Name = "Sexta-feira")]
        Sexta = 5,

        [Display(Name = "Sábado")]
        Sabado = 6,

        [Display(Name = "Domingo")]
        Domingo = 7
    }
    public enum StatusTurma
    {
        Ativa = 1,
        Inativa = 2,
        Concluida = 3,
        Cancelada = 4
    }
}
