using System.ComponentModel.DataAnnotations;

namespace EscolaMusica.Models
{
    public class Curso
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do curso é obrigatório.")]
        [Display(Name = "Nome do curso")]
        [StringLength(120, ErrorMessage = "O nome deve ter no máximo 120 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Display(Name = "Descrição")]
        [StringLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres.")]
        public string Descricao { get; set; } = string.Empty;

        [Required(ErrorMessage = "A carga horária é obrigatória.")]
        [Display(Name = "Carga horária (horas)")]
        [Range(1, 300, ErrorMessage = "A carga horária deve estar entre 1 e 300 horas.")]
        public int CargaHoraria { get; set; }

        [Required(ErrorMessage = "O valor do curso é obrigatório.")]
        [Display(Name = "Valor do curso")]
        [Range(0.01, 9999.99, ErrorMessage = "O valor deve ser entre R$ 0,01 e R$ 9.999,99.")]
        [DataType(DataType.Currency)]
        public decimal Valor { get; set; }

        // Relacionamentos
        [Display(Name = "Turmas")]
        public ICollection<Turma> Turmas { get; set; } = new List<Turma>();

        [Display(Name = "Matrículas")]
        public ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();
    }
}
