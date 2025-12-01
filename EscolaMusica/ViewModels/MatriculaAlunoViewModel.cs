using System.ComponentModel.DataAnnotations;
using EscolaMusica.Models; // Para usar StatusMatricula

namespace EscolaMusica.ViewModels
{
    public class MatriculaAlunoViewModel
    {
        public int MatriculaId { get; set; }

        [Display(Name = "Turma")]
        // Nome da turma ou instrumento/nível
        public string NomeTurma { get; set; } = "Não Definida";

        [Display(Name = "Professor")]
        public string NomeProfessor { get; set; } = "Em Breve";

        [Display(Name = "Data de Início")]
        [DataType(DataType.Date)]
        public DateTime DataMatricula { get; set; }

        [Display(Name = "Status")]
        public StatusMatricula Status { get; set; }

        [Display(Name = "Dia/Hora")]
        public string DiaHoraAula { get; set; } = string.Empty;

        [Display(Name = "Conceito")]
        public Conceito Conceito { get; set; } 
    }
}