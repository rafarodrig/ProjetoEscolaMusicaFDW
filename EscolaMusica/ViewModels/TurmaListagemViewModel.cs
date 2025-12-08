using EscolaMusica.Models;
using System.ComponentModel.DataAnnotations;

namespace EscolaMusica.ViewModels
{
    public class TurmaListagemViewModel
    {
        public int Id { get; set; }
        public string Nome { get; set; }

        [Display(Name = "Professor")]
        public string ProfessorNome { get; set; }

        [Display(Name = "Sala")]
        public string SalaNome { get; set; }

        [Display(Name = "Valor")]
        public decimal Valor { get; set; }

        [Display(Name = "Data Inicio")]
        public DateTime DataInicio { get; set; }

        [Display(Name = "Data Fim")]
        public DateTime DataFim { get; set; }

        [Display(Name = "Status")]
        public StatusTurma StatusTurma { get; set; }

        [Display(Name = "Dia da Semana")]
        public DiaSemana DiaSemana { get; set; }

        [Display(Name = "Turno")]
        public Turno Turno { get; set; }

        [Display(Name = "Alunos matriculados")]
        public int AlunosAtivos { get; set; } 
    }
}
